using Core;
using UnityEngine;
using Zenject;

public class MainInstaller : MonoInstaller
{
    [SerializeField] private GhostObject ghostObject;
    [SerializeField] private FsmExecutor fsmExecutor;
    
    public override void InstallBindings()
    {
        Container.Bind<GhostObject>().FromInstance(ghostObject).AsSingle();
        Container.Bind<FsmExecutor>().FromInstance(fsmExecutor).AsSingle();
    }
}