using System;
using UnityEngine;
using Zenject;

namespace Core
{
    public class FsmExecutor : MonoBehaviour
    {
        private FSM fsm;
        
        [Inject] private UiController uiController;
        [Inject] private InputActions gameInput;
        [Inject] private GhostObject ghostObject;
        [Inject] private BuildingImagesContainer buildingImagesContainer;
        [Inject] private IConfigService configService;
        [Inject] private IBuildingFactory buildingFactory;

        public delegate void OnFsmConfirmDelegate(string buildingId, Vector2 position);
        public OnFsmConfirmDelegate OnFsmBuildExecute;
        public OnFsmConfirmDelegate OnFsmDestroyExecute;

        void Start()
        {
            fsm = new FSM();
            
            fsm.AddState(new FsmStateNeutral(fsm, ghostObject.transform));
            fsm.AddState(new FsmStateBuild(fsm, gameInput, ghostObject, OnFsmBuildExecute, buildingImagesContainer, configService, buildingFactory));
            fsm.AddState(new FsmStateDestroy(fsm, gameInput, ghostObject, OnFsmDestroyExecute));
            
            fsm.SetState<FsmStateNeutral>();
            
            buildingImagesContainer.gameObject.SetActive(false);
        }

        void Update()
        {
            fsm.Update();
        }

        private void OnEnable()
        {
            uiController.onBuildButtonPressed += OnBuildButtonPressed;
            uiController.onDeleteButtonPressed += OnDeleteButtonPressed;
        }

        private void OnDisable()
        {
            uiController.onBuildButtonPressed -= OnBuildButtonPressed;
            uiController.onDeleteButtonPressed -= OnDeleteButtonPressed;
        }

        private void OnBuildButtonPressed()
        {
            fsm.SetState<FsmStateBuild>();
        }

        private void OnDeleteButtonPressed()
        {
            fsm.SetState<FsmStateDestroy>();
        }
    }
}