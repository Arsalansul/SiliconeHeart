using System;
using System.Collections.Generic;

public class FSM
{
    private FsmState CurrentState { get; set; }
    private Dictionary<Type, FsmState> states = new Dictionary<Type, FsmState>();

    public void AddState(FsmState state)
    {
        states.Add(state.GetType(), state);
    }

    public void SetState<T>() where T : FsmState
    {
        var type = typeof(T);

        if (CurrentState != null && CurrentState.GetType() == type)
        {
            return;
        }

        if (states.TryGetValue(type, out var state))
        {
            CurrentState?.Exit();
            CurrentState = state;
            CurrentState.Enter();
        }
    }

    public void Update()
    {
        CurrentState?.Update();
    }
}
