using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
[GenerateSerializationForTypeAttribute(typeof(PlayerStatesManager.PlayerStates))]
public class PlayerStatesManager : StateMachineAbstract<PlayerStatesManager.PlayerStates>
{
  public enum PlayerStates
    {
        idle,
        walk,
        jump,
        air,
        hurt,
        death,
        revive
    }
   public PlayerAbstractState.StateType GetStateType()
    {
        return ((PlayerAbstractState)currentState).stateType;
    }
}
