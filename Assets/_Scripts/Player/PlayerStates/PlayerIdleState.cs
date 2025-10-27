using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerIdleState : PlayerAbstractState
{
    public override void EnterState()
    {
        if (!IsOwner) return;
       
        _componentsManager.playerRigidbody.linearVelocity = new Vector2(0, _componentsManager.playerRigidbody.linearVelocityY);
        _componentsManager.inputScript.Jump.performed += SwitchToJump;
    }
 
    public override void ExitState()
    {
        if (!IsOwner) return;
        _componentsManager.inputScript.Jump.performed -= SwitchToJump;
    }

    public override void FixedUpdateState()
    {
        if (!IsOwner) return;
        _componentsManager.playerRigidbody.linearVelocity =Vector2.Lerp( _componentsManager.playerRigidbody.linearVelocity,new Vector2(0, _componentsManager.playerRigidbody.linearVelocityY),0.125f);
        if (CheckBottomCollision() == false)
        {
            StartCoroutine(FallDelay());
        }
        if (_componentsManager.inputScript.Walk.ReadValue<float>() != 0)
        {
            _StatesManager.SwitchState(PlayerStatesManager.PlayerStates.walk);
        }
    }

  private void SwitchToJump(InputAction.CallbackContext context)
    {
        _StatesManager.SwitchState(PlayerStatesManager.PlayerStates.jump);
    }
    public override void UpdateState()
    {
        if (!IsOwner) return;
    }

    
}
