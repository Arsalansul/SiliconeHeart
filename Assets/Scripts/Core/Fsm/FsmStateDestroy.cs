using Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FsmStateDestroy : FsmActiveState
{
    public FsmStateDestroy(FSM fsm, 
        InputActions gameInputActions, 
        GhostObject ghost, 
        FsmExecutor.OnFsmConfirmDelegate confirmDelegate) : 
        base(fsm, gameInputActions, ghost, confirmDelegate)
    {
    }
    
    private Color ghostColor = new Color(1f, 0f, 0f, 0.5f);

    public override void Enter()
    {
        base.Enter();
        inputActions.GameInputs.MouseClickLeft.performed += OnConfirm;
        inputActions.GameInputs.Accept.performed += OnConfirm;
        ghost.SetBackgroundColor(ghostColor);
        ghost.SetBackgroundScale(new Vector2(1f, 1f));
        ghost.SetSpriteEnable(false);
    }

    public override void Exit()
    {
        base.Exit();
        inputActions.GameInputs.MouseClickLeft.performed -= OnConfirm;
        inputActions.GameInputs.Accept.performed -= OnConfirm;
    }

    private void OnConfirm(InputAction.CallbackContext context)
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("Mouse is over a UI element.");
            return;
        }
        
        onFsmConfirm?.Invoke("", ghost.transform.position);
    }
}