using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
public abstract class StateMachineAbstract<StatesEnum> : NetworkBehaviour where StatesEnum: Enum
{
    protected Dictionary<StatesEnum, BaseStateAbstract<StatesEnum>> States = new Dictionary<StatesEnum, BaseStateAbstract<StatesEnum>>();

    protected BaseStateAbstract<StatesEnum> currentState;

    public event Action<StatesEnum,StatesEnum> StateChangedEvent;

    protected StatesEnum previusStateKey;
    protected virtual void Awake()
    {
            foreach (var state in GetComponents<BaseStateAbstract<StatesEnum>>())
            {
                States.Add(state.stateKey, state);

                if (state.startingState) currentState = state;
            }
        
    }
    protected void Start()
    {
        if (!IsOwner) return;
        currentState.EnterState();
        
    }
    protected void FixedUpdate()
    {
        if (!IsOwner) return;

        currentState.FixedUpdateState();
    }
    protected void Update()
    {
        if (!IsOwner) return;

        currentState.UpdateState();
    }

    public StatesEnum GetStateKey()
    {
        return currentState.stateKey;
    }
    public virtual void SwitchToPreviousState()
    {
         SwitchState(previusStateKey);
    }
    public IEnumerator SwitchStateBackToBackCoroutine(float delay,StatesEnum newState, StatesEnum afterState)
    {
        SwitchState(newState);
        yield return new WaitForSeconds(delay);
        SwitchState(afterState);
    }

    public void SwitchStateBackToBack(float delay, StatesEnum newState, StatesEnum afterState, ulong id)
    {
        if (IsServer)
        {
            SwitchStateBackToBackClientRpc(delay, newState, afterState, id);
        }
        else
        SwitchStateBackToBackServerRpc(delay, newState, afterState, id);
    }
    [ServerRpc(RequireOwnership =false)]
    private void SwitchStateBackToBackServerRpc(float delay, StatesEnum newState, StatesEnum afterState, ulong id)
    {
        SwitchStateBackToBackClientRpc(delay, newState, afterState, id);
    }
    [ClientRpc]
    private void SwitchStateBackToBackClientRpc(float delay, StatesEnum newState, StatesEnum afterState, ulong id)
    {
        if (id == OwnerClientId)
        {
            StartCoroutine(SwitchStateBackToBackCoroutine(delay, newState, afterState));
        }
    }
    public virtual void SwitchState(StatesEnum key)
    {
        if (!IsOwner) return;
       if (!States.ContainsKey(key))
            {
                return;
            }
            currentState.ExitState();
            previusStateKey = currentState.stateKey;
          
            StateChangedEvent?.Invoke(currentState.stateKey, key);
            currentState = States[key];
           
            currentState.EnterState();

      
        if (!IsServer)
        {

            SwitchStateServerRpc(key);

        }
    }
    [ServerRpc(RequireOwnership =false)]
    public virtual void SwitchStateServerRpc(StatesEnum key)
    {
        if (!States.ContainsKey(key))
        {
            return;
        }
      
        currentState.ExitState();
        previusStateKey = currentState.stateKey;
       
        StateChangedEvent?.Invoke(currentState.stateKey, key);
        currentState = States[key];
       
        currentState.EnterState();

      
    }
}
