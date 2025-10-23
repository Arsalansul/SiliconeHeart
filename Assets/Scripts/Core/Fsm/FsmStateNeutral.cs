using UnityEngine;
using UnityEngine.InputSystem;

public class FsmStateNeutral : FsmState
{
    private Transform target;
    public FsmStateNeutral(FSM fsm, Transform target) : base(fsm)
    {
        this.target = target;
    }

    public override void Enter()
    {
        Debug.Log("FsmStateNeutral Enter");
        target.gameObject.SetActive(false);
    }

    public override void Exit()
    {
        Debug.Log("FsmStateNeutral Exit");
    }
}