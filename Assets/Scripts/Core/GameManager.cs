using UnityEngine;
using Zenject;

namespace Core
{
    public class GameManager: MonoBehaviour
    {
        [Inject] private FsmExecutor fsmExecutor;
        [Inject] private IConfigService configService;
        [Inject] private IBuildingFactory buildingFactory;

        private void OnEnable()
        {
            fsmExecutor.OnFsmBuildExecute += OnBuild;
            fsmExecutor.OnFsmDestroyExecute += OnDestroyExecute;
            configService.OnConfigsLoaded += OnConfigsLoaded;
        }

        private void OnDisable()
        {
            fsmExecutor.OnFsmBuildExecute -= OnBuild;
            fsmExecutor.OnFsmDestroyExecute -= OnDestroyExecute;
            configService.OnConfigsLoaded -= OnConfigsLoaded;
        }

        private void OnBuild(string buildingId, Vector2 position)
        {
            var positionV3 = new Vector3(position.x, position.y, -0.1f);
            var completedBuildingConfig = configService.AddCompletedBuilding(buildingId, positionV3);
            buildingFactory.CreateBuilding(buildingId, positionV3, completedBuildingConfig);
        }

        private void OnDestroyExecute(string buildingId, Vector2 position)
        {
            if (buildingFactory.TryDeleteBuilding(position, out var buildingConfig))
            {
                configService.RemoveCompletedBuildingConfig(buildingConfig);
                Debug.Log("Destroyed");
            }
        }

        private void OnConfigsLoaded()
        {
            for (int i = 0; i < configService.GetCompetedBuildingConfigsCount(); i++)
            {
                var completedBuilding = configService.GetCompetedBuildingConfig(i);
                buildingFactory.CreateBuilding(completedBuilding.id, completedBuilding.position, completedBuilding);
            }
        }
    }
}