using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace MonoInstallers
{
    public class UiInstaller : MonoInstaller
    {
        [SerializeField] private SelectBuildingImage selectBuildingImage;
        [SerializeField] private BuildingImagesContainer buildingImagesContainer;
        [SerializeField] private UiController uiController;
        public override void InstallBindings()
        {
            Container.Bind<SelectBuildingImage>().FromInstance(selectBuildingImage).AsCached();
            Container.Bind<BuildingImagesContainer>().FromInstance(buildingImagesContainer).AsSingle();
            Container.Bind<UiController>().FromInstance(uiController).AsSingle();
        }
    }
}