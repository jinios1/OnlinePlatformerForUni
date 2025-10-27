using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerKnockbackState : PlayerAbstractState
{
    public override void EnterState()
    {
       if (IsOwner)
        {
            SetAnimationServerRpc();
        }
    }
    [ServerRpc]
    private void SetAnimationServerRpc()
    {
        _componentsManager.animator.SetBool("Hurt", true);
    }
    public override void ExitState()
    {
        if (IsOwner)
        ResetAnimationServerRpc();
        return;
    }
    [ServerRpc]
    private void ResetAnimationServerRpc()
    {
        _componentsManager.animator.SetBool("Hurt",false);
    }
    public override void FixedUpdateState()
    {
        return;
    }

    public override void UpdateState()
    {
        return;
    }

 
}
