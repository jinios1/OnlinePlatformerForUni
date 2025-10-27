using System.Collections;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerWalkState : PlayerAbstractState
{
    [SerializeField] private float _soundDelay;

    [SerializeField] private AudioClip[] _walkSounds;
    public override void EnterState()
    {
        if (!IsOwner) return;
     //   _componentsManager.animator.SetBool("Walk", true);
        StartAnimationServerRpc();
        _componentsManager.inputScript.Jump.performed += SwitchToJump;

     
            StartCoroutine(PlaySoundForAll());
        
    }
    [ServerRpc]
    private void StartAnimationServerRpc()
    {
        _componentsManager.animator.SetBool("Walk", true);
    }

    private IEnumerator PlaySoundForAll()
    {
        while (_StatesManager.GetStateKey() == this.stateKey)
        {
            AudioManager.audioManager.PlaySound(_walkSounds[UnityEngine.Random.Range(0, _walkSounds.Length)]);
            PlaySoundServerRpc();
            yield return new WaitForSeconds(_soundDelay);
        }
    }
    [ServerRpc]
    private void PlaySoundServerRpc()
    {
        AudioManager.audioManager.PlaySound(_walkSounds[UnityEngine.Random.Range(0, _walkSounds.Length)]);
        PlaySoundClientRpc();
    }
    [ClientRpc]
    private void PlaySoundClientRpc()
    {if (!IsServer&&!IsOwner)
        AudioManager.audioManager.PlaySound(_walkSounds[UnityEngine.Random.Range(0, _walkSounds.Length)]);
    }
    public override void ExitState()
    {
        if (!IsOwner) return;
        EndAnimationServerRpc();
        _componentsManager.inputScript.Jump.performed -= SwitchToJump;
    }
    [ServerRpc]
    private void EndAnimationServerRpc()
    {
        _componentsManager.animator.SetBool("Walk", false);
    }
    public override void FixedUpdateState()
    {
        if (!IsOwner) return;

        if (CheckBottomCollision() == false)
        {
            StartCoroutine(FallDelay());
        }
        Move(_componentsManager.inputScript.Walk.ReadValue<float>());
      
    }

    private void Move(float xInput)
    {
        if (xInput == 0)
        {
            _StatesManager.SwitchState(PlayerStatesManager.PlayerStates.idle);
            return;
        }
        float newSpeed = math.lerp(_componentsManager.playerRigidbody.linearVelocityX, xInput * _componentsManager.PlayerStats.walkSpeed,_componentsManager.PlayerStats.accelerationLerp);

        _componentsManager.playerRigidbody.linearVelocity = new Vector2(newSpeed, _componentsManager.playerRigidbody.linearVelocityY);

     
 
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
