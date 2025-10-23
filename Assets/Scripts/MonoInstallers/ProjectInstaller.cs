using System;
using UnityEngine;
using Zenject;

public class ProjectInstaller : MonoInstaller
{
    private ConfigService configService;
    public override void InstallBindings()
    {
        configService = new ConfigService();
        var gameInput = new InputActions();
        gameInput.Enable();
        
        Container.Bind<InputActions>().FromInstance(gameInput).AsSingle();
        Container.Bind<IConfigService>().FromInstance(configService).AsSingle().NonLazy();
        Container.Bind<IBuildingFactory>().To<BuildingFactory>().FromNewComponentOnRoot().AsSingle().NonLazy();
    }

    private void OnApplicationQuit()
    {
        configService.SaveMap();
    }
}