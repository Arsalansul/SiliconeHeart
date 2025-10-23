using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Zenject;

public interface IBuildingFactory
{
    void CreateBuilding(string buildingId, Vector3 position, CompletedBuilding completedBuildingConfig);
    bool CanCreateBuilding(string buildingId, Vector3 position);
    bool TryDeleteBuilding(Vector3 position, out CompletedBuilding buildingConfig);
}
public class BuildingFactory : MonoBehaviour, IBuildingFactory
{
    [Inject] private IConfigService configService;

    Dictionary<CompletedBuilding, GameObject> buildings = new ();
    
    public void CreateBuilding(string buildingId, Vector3 position, CompletedBuilding completedBuildingConfig)
    {
        var addressablesPath = configService.GetBuildingConfig(buildingId).visuals.prefabPath;
        var handle = Addressables.InstantiateAsync(addressablesPath, position, Quaternion.identity);
        handle.Completed += (op) =>
        {
            if (op.Status == AsyncOperationStatus.Succeeded)
            {
                buildings.Add(completedBuildingConfig, op.Result);
            }
            else
            {
                Debug.LogError($"Failed to load building prefab: {handle.Status}");
            }
        };
    }

    public bool CanCreateBuilding(string buildingId, Vector3 position)
    {
        var buildingConfig = configService.GetBuildingConfig(buildingId);
            
        var buildingSize = buildingConfig.size;
        var leftBottomCorner = position - new Vector3(buildingSize.width / 2f, buildingSize.height / 2f, 0);
        var rect = new Rect(leftBottomCorner, buildingSize.ToVector2Int());

        return !IsRectOverlappingWithCompleteBuildings(rect, out var completedBuildingConfig);
    }

    public bool TryDeleteBuilding(Vector3 position, out CompletedBuilding buildingConfig)
    {
        var leftBottomCorner = position - new Vector3(0.5f, 0.5f, 0);
        var rect = new Rect(leftBottomCorner, new Vector2(1, 1));

        if (IsRectOverlappingWithCompleteBuildings(rect, out buildingConfig))
        {
            Addressables.ReleaseInstance(buildings[buildingConfig]);
            buildings.Remove(buildingConfig);
            return true;
        }
        
        return false;
    }

    private bool IsRectOverlappingWithCompleteBuildings(Rect rect, out CompletedBuilding buildingConfig)
    {
        buildingConfig = null;
        for (int i = 0; i < configService.GetCompetedBuildingConfigsCount(); i++)
        {
            var completedBuilding = configService.GetCompetedBuildingConfig(i);
            var completeBuildingConfig = configService.GetBuildingConfig(completedBuilding.id);
            var completeBuildingSize = completeBuildingConfig.size;
            var completedLeftBottomCorner = completedBuilding.position - new Vector3(completeBuildingSize.width / 2f, completeBuildingSize.height / 2f, 0);
            var rectCompletedBuilding = new Rect(completedLeftBottomCorner, completeBuildingSize.ToVector2Int());

            if (rect.Overlaps(rectCompletedBuilding))
            {
                buildingConfig = completedBuilding;
                return true;
            }
        }

        return false;
    }
}