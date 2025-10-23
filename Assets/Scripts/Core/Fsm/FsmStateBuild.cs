using Core;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.ResourceManagement.AsyncOperations;

public class FsmStateBuild : FsmActiveState
{
    public FsmStateBuild(FSM fsm, 
        InputActions gameInputActions, 
        GhostObject ghost, 
        FsmExecutor.OnFsmConfirmDelegate confirmDelegate,
        BuildingImagesContainer buildingImagesContainer,
        IConfigService configService,
        IBuildingFactory buildingFactory) : 
        base(fsm, gameInputActions, ghost, confirmDelegate)
    {
        this.buildingImagesContainer = buildingImagesContainer;
        this.configService = configService;
        this.buildingFactory = buildingFactory;
    }
    
    private BuildingImagesContainer buildingImagesContainer;
    private Color ghostColorPositive = new Color(0f, 1f, 0f, 0.5f);
    private Color ghostColorNegative = new Color(1f, 0f, 0f, 0.5f);
    private IConfigService configService;
    private BuildingConfig currentBuildingConfig;
    private IBuildingFactory buildingFactory;

    public override void Enter()
    {
        base.Enter();
        inputActions.GameInputs.MouseClickLeft.performed += OnConfirm;
        inputActions.GameInputs.Accept.performed += OnConfirm;
        buildingImagesContainer.OnSelectBuildingImage += OnSelectBuildingImage;
        buildingImagesContainer.gameObject.SetActive(true);
        
        inputActions.GameInputs.Left.performed += OnGhostPositionChanged;
        inputActions.GameInputs.Right.performed += OnGhostPositionChanged;
        inputActions.GameInputs.Up.performed += OnGhostPositionChanged;
        inputActions.GameInputs.Down.performed += OnGhostPositionChanged;
        inputActions.GameInputs.MousePosition.performed += OnGhostPositionChanged;
        ghost.SetBackgroundColor(ghostColorPositive);
        ghost.SetSpriteEnable(true);
    }

    public override void Exit()
    {
        base.Exit();
        inputActions.GameInputs.MouseClickLeft.performed -= OnConfirm;
        inputActions.GameInputs.Accept.performed -= OnConfirm;
        buildingImagesContainer.OnSelectBuildingImage -= OnSelectBuildingImage;
        
        inputActions.GameInputs.Left.performed -= OnGhostPositionChanged;
        inputActions.GameInputs.Right.performed -= OnGhostPositionChanged;
        inputActions.GameInputs.Up.performed -= OnGhostPositionChanged;
        inputActions.GameInputs.Down.performed -= OnGhostPositionChanged;
        inputActions.GameInputs.MousePosition.performed -= OnGhostPositionChanged;
        buildingImagesContainer.gameObject.SetActive(false);
    }

    private void OnGhostPositionChanged(InputAction.CallbackContext obj)
    {
        if (buildingFactory.CanCreateBuilding(currentBuildingConfig.id, ghost.transform.position))
        {
            ghost.SetBackgroundColor(ghostColorPositive);
        }
        else
        {
            ghost.SetBackgroundColor(ghostColorNegative);
        }
    }

    private void OnConfirm(InputAction.CallbackContext context)
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("Mouse is over a UI element.");
            return;
        }

        if (!buildingFactory.CanCreateBuilding(currentBuildingConfig.id, ghost.transform.position))
        {
            Debug.Log("Can't create building.");
            return;
        }
        onFsmConfirm?.Invoke(currentBuildingConfig.id, ghost.transform.position);
    }

    private void OnSelectBuildingImage(int index)
    {
        currentBuildingConfig = configService.GetBuildingConfigByIndex(index);
        var handle = Addressables.LoadAssetAsync<Sprite>(currentBuildingConfig.visuals.spritePath);

        handle.Completed += (op) =>
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                ghost.SetSprite(op.Result);
            }
            else
            {
                Debug.Log("failed to load sprite");
            }
            Addressables.Release(handle);
        };
        
        ghost.SetBackgroundScale(currentBuildingConfig.size.ToVector2Int());
    }
}