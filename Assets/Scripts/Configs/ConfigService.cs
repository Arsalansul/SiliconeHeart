using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public interface IConfigService
{
    BuildingConfig GetBuildingConfig(string id);
    List<BuildingConfig> GetAllBuildingConfigs();
    BuildingConfig GetBuildingConfigByIndex(int index);
    void ReloadConfigs();
    event Action OnConfigsLoaded;
    CompletedBuilding AddCompletedBuilding(string buildingId, Vector3 position);
    void SaveMap();
    void RemoveCompletedBuildingConfig(CompletedBuilding config);
    int GetCompetedBuildingConfigsCount();
    CompletedBuilding GetCompetedBuildingConfig(int index);
}

public class ConfigService : IConfigService
{
    private const string BUILDING_CONFIGS_PATH = "Configs/BuildingConfigs";
    private const string MAP_CONFIGS_PATH = "MapConfig.json";

    public event Action OnConfigsLoaded;
    
    private readonly Dictionary<string, BuildingConfig> _buildingConfigs = new();
    private List<BuildingConfig> _buildingConfigsList = new();
    private MapConfig mapConfig;
    
    private bool isBuildingConfigsLoaded = false;
    private bool isMapConfigLoaded = false;

    public ConfigService()
    {
        LoadBuildingConfigs();
        LoadMapConfig();
    }
    
    private void LoadBuildingConfigs()
    {
        var buildingConfigsHandle = Addressables.LoadAssetAsync<TextAsset>(BUILDING_CONFIGS_PATH);
        buildingConfigsHandle.Completed += OnBuildingConfigsLoadingComplete;
    }

    private void LoadMapConfig()
    {
        string filePath = Path.Combine(Application.persistentDataPath, MAP_CONFIGS_PATH);
        string jsonData;

        if (!File.Exists(filePath))
        {
            Debug.LogWarning("Save file not found at: " + filePath);
            mapConfig = new MapConfig();
            SaveMap();
        }
        
        jsonData = File.ReadAllText(filePath);
        
        try
        {
            mapConfig = JsonUtility.FromJson<MapConfig>(jsonData);
            isMapConfigLoaded = true;
            Debug.Log($"Loaded map configuration");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to parse game config: {e.Message}");
        }
        
        TrySendOnLoadedEvent();
    }

    private void OnBuildingConfigsLoadingComplete(AsyncOperationHandle<TextAsset> handle)
    {
        TextAsset buildingConfigFile;
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            buildingConfigFile = handle.Result;
        }
        else
        {
            Debug.LogError($"Failed to load building configs: {handle.Status}");
            return;
        }
        try
        {
            var wrapper = JsonUtility.FromJson<BuildingConfigWrapper>(buildingConfigFile.text);
            _buildingConfigs.Clear();
            _buildingConfigsList = wrapper.buildings;

            foreach (var config in wrapper.buildings)
            {
                _buildingConfigs[config.id] = config;
            }
            
            isBuildingConfigsLoaded = true;
            Debug.Log($"Loaded {_buildingConfigs.Count} building configurations");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to parse building configs: {e.Message}");
        }
        
        Addressables.Release(handle);

        TrySendOnLoadedEvent();
    }

    public BuildingConfig GetBuildingConfig(string id)
    {
        return _buildingConfigs.GetValueOrDefault(id);
    }

    public List<BuildingConfig> GetAllBuildingConfigs()
    {
        return _buildingConfigsList;
    }

    public BuildingConfig GetBuildingConfigByIndex(int index)
    {
        return index >= 0 && index < _buildingConfigsList.Count ? _buildingConfigsList[index] : null;
    }

    public void ReloadConfigs()
    {
        LoadBuildingConfigs();
        LoadMapConfig();
    }

    public CompletedBuilding AddCompletedBuilding(string buildingId, Vector3 position)
    {
        var completedBuildingConfig = new CompletedBuilding()
        {
            id = buildingId,
            position = position,
        };
        mapConfig.completedBuildings.Add(completedBuildingConfig);
        return completedBuildingConfig;
    }

    public void SaveMap()
    {
        string filePath = Path.Combine(Application.persistentDataPath, MAP_CONFIGS_PATH);
        var jsonContent = JsonUtility.ToJson(mapConfig, true);
        File.WriteAllText(filePath, jsonContent);
    }

    public void RemoveCompletedBuildingConfig(CompletedBuilding config)
    {
        mapConfig.completedBuildings.Remove(config);
    }

    public int GetCompetedBuildingConfigsCount()
    {
        return mapConfig.completedBuildings.Count;
    }

    public CompletedBuilding GetCompetedBuildingConfig(int index)
    {
        return mapConfig.completedBuildings[index];
    }

    private void TrySendOnLoadedEvent()
    {
        if (isMapConfigLoaded && isBuildingConfigsLoaded)
        {
            OnConfigsLoaded?.Invoke();
        }
    }
}

[System.Serializable]
public class BuildingConfigWrapper
{
    public string version;
    public string lastUpdated;
    public List<BuildingConfig> buildings;
}