using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAirState : PlayerAbstractState
{
    [SerializeField] protected float _timeJumpRemember = 1f;

    [SerializeField] private bool _jumpBuffering;

    [SerializeField] private NetworkObject _landEffectPrefab;
    public override void EnterState()
    {
        if (!IsOwner) return;


        _componentsManager.playerRigidbody.gravityScale = _componentsManager.PlayerStats.downGravity;
        StartAnimationServerRpc();
    }
    [ServerRpc]
    private void StartAnimationServerRpc()
    {
        _componentsManager.animator.SetBool("Jump", true);
    }
    public override void ExitState()
    {
        if (!IsOwner) return;
        ExitAnimationServerRpc();
        StopAllCoroutines();
        _componentsManager.playerRigidbody.gravityScale = _componentsManager.PlayerStats.normalGravity;
    }
    [ServerRpc]
    private void ExitAnimationServerRpc()
    {
        NetworkManager.SpawnManager.InstantiateAndSpawn(_landEffectPrefab, OwnerClientId, true, false, false, transform.position, Quaternion.identity);
        _componentsManager.animator.SetBool("Jump", false);
    }
    public override void FixedUpdateState()
    {
        if (!IsOwner) return;
        CheckState();

        MoveInAir(_componentsManager.inputScript.Walk.ReadValue<float>());
    }

    protected virtual void JumpBuffer(InputAction.CallbackContext context)
    {
        if (!_jumpBuffering)
        {
            _jumpBuffering = true;

            StartCoroutine(JumpBuffering());
        }
    }
    private IEnumerator JumpBuffering()
    {
        yield return new WaitForSeconds(_timeJumpRemember);

        _jumpBuffering = false;

    }
    protected virtual void CheckState()
    {

        if (CheckBottomCollision())
        {
            if (_jumpBuffering)
            {
               _StatesManager.SwitchState(PlayerStatesManager.PlayerStates.jump);
            }
            else if (_componentsManager.playerRigidbody.linearVelocity.x != 0)
            {
                _StatesManager.SwitchState(PlayerStatesManager.PlayerStates.walk);
            }
            else
            {
                _StatesManager.SwitchState(PlayerStatesManager.PlayerStates.idle);
            }
        }
    }
    protected virtual void MoveInAir(float xDirection)
    {
       // _componentsManager.playerRigidbody.AddForce(_componentsManager.PlayerStats.airSpeed * xDirection*Vector2.right, ForceMode2D.Force);
       _componentsManager.playerRigidbody.linearVelocity = new Vector2(_componentsManager.PlayerStats.airSpeed * xDirection, _componentsManager.playerRigidbody.linearVelocity.y);

       
    }
   
    public override void UpdateState()
    {
        if (!IsOwner) return;
    }
}
