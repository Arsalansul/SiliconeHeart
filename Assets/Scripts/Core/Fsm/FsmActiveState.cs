using System;
using Core;
using UnityEngine;
using UnityEngine.InputSystem;

public class FsmActiveState : FsmState
{
    protected InputActions inputActions;
    protected GhostObject ghost;
    protected FsmExecutor.OnFsmConfirmDelegate onFsmConfirm;
    
    public FsmActiveState(FSM fsm, 
        InputActions gameInputActions, 
        GhostObject ghost, 
        FsmExecutor.OnFsmConfirmDelegate confirmDelegate) : base(fsm)
    {
        inputActions = gameInputActions;
        this.ghost = ghost;
        onFsmConfirm = confirmDelegate;
    }

    public override void Enter()
    {
        inputActions.GameInputs.MouseClickRight.performed += OnCancel;
        inputActions.GameInputs.Cancel.performed += OnCancel;
        inputActions.GameInputs.Left.performed += OnLeftButtonPerformed;
        inputActions.GameInputs.Right.performed += OnRightButtonPerformed;
        inputActions.GameInputs.Up.performed += OnUpButtonPerformed;
        inputActions.GameInputs.Down.performed += OnDownButtonPerformed;
        inputActions.GameInputs.MousePosition.performed += OnMousePositionPerformed;

        var mousePosition = inputActions.GameInputs.MousePosition.ReadValue<Vector2>();
        var position = Camera.main.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, -0.1f));
        ghost.transform.position = TrimPosition(position);
        ghost.gameObject.SetActive(true);
    }

    public override void Exit()
    {
        inputActions.GameInputs.MouseClickRight.performed -= OnCancel;
        inputActions.GameInputs.Cancel.performed -= OnCancel;
        inputActions.GameInputs.Left.performed -= OnLeftButtonPerformed;
        inputActions.GameInputs.Right.performed -= OnRightButtonPerformed;
        inputActions.GameInputs.Up.performed -= OnUpButtonPerformed;
        inputActions.GameInputs.Down.performed -= OnDownButtonPerformed;
        inputActions.GameInputs.MousePosition.performed -= OnMousePositionPerformed;
    }

    private Vector3 TrimPosition(Vector3 position)
    {
        return new Vector3((int)position.x + Mathf.Sign(position.x) * 0.5f, (int)position.y + Mathf.Sign(position.y) * 0.5f, position.z);
    }

    #region InputSubs

    private void OnCancel(InputAction.CallbackContext context)
    {
        Fsm.SetState<FsmStateNeutral>();
    }

    private void OnLeftButtonPerformed(InputAction.CallbackContext context)
    {
        ghost.transform.position = TrimPosition(ghost.transform.position + Vector3.left);
    }

    private void OnRightButtonPerformed(InputAction.CallbackContext context)
    {
        ghost.transform.position = TrimPosition(ghost.transform.position + Vector3.right);
    }

    private void OnUpButtonPerformed(InputAction.CallbackContext context)
    {
        ghost.transform.position = TrimPosition(ghost.transform.position + Vector3.up);
    }

    private void OnDownButtonPerformed(InputAction.CallbackContext context)
    {
        ghost.transform.position = TrimPosition(ghost.transform.position + Vector3.down);
    }

    private void OnMousePositionPerformed(InputAction.CallbackContext context)
    {
        var position = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
        position.z = -0.1f;
        ghost.transform.position = TrimPosition(position);
    }

    #endregion
}