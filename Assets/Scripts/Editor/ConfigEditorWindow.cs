using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ConfigEditorWindow : EditorWindow
{
    private string _jsonContent;
    private Vector2 _scrollPosition;

    [MenuItem("Tools/Config Editor")]
    public static void ShowWindow()
    {
        GetWindow<ConfigEditorWindow>("Config Editor");
    }

    private void OnGUI()
    {
        GUILayout.Label("Building Config Editor", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Load Building Configs"))
        {
            LoadBuildingConfigs();
        }
        
        if (GUILayout.Button("Save Building Configs"))
        {
            SaveBuildingConfigs();
        }
        
        _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);
        _jsonContent = EditorGUILayout.TextArea(_jsonContent, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
    }

    private void LoadBuildingConfigs()
    {
        var handle = Addressables.LoadAssetAsync<TextAsset>("Configs/BuildingConfigs");
        handle.Completed += (op) =>
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                _jsonContent = handle.Result.text;
            }
            else
            {
                Debug.LogError("Fail load config");
            }
            Addressables.Release(handle.Result);
        };
    }

    private void SaveBuildingConfigs()
    {
        string path = "Assets/Resources_moved/Configs/BuildingConfigs.json";
        var buildingConfigWrapper = JsonUtility.FromJson<BuildingConfigWrapper>(_jsonContent);
        buildingConfigWrapper.lastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        _jsonContent = JsonUtility.ToJson(buildingConfigWrapper, true);
        File.WriteAllText(path, _jsonContent);
        AssetDatabase.Refresh();
    }
}
