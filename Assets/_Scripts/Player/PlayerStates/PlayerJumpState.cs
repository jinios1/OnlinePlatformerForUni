using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerJumpState : PlayerAbstractState
{
    private bool _inJump = false;
    [SerializeField] private AudioClip _jumpSound;

    [SerializeField] private ParticleSystem _jumpEffect;
    public override void EnterState()
    {
        if (!IsOwner) return;
        //     _componentsManager.animator.SetBool("Jump", true);
        _componentsManager.playerRigidbody.gravityScale = _componentsManager.PlayerStats.normalGravity;
        StartAnimationServerRpc();
        StartCoroutine(JumpCancelDelay());

        AudioManager.audioManager.PlaySound(_jumpSound);
        if (!IsServer)
        {
            PlaySoundServerRpc();
        }
        else
        {
            PlaySoundClientRpc();
        }
        Jump();
    }

    [ServerRpc]
    private void PlaySoundServerRpc()
    {
        if (!IsOwner)
        AudioManager.audioManager.PlaySound(_jumpSound);
       
        PlaySoundClientRpc();
    }
    [ClientRpc]
    private void PlaySoundClientRpc()
    {
        _jumpEffect.Play();
        if (!IsServer && !IsOwner)
            AudioManager.audioManager.PlaySound(_jumpSound);
    }
    [ServerRpc]
    private void StartAnimationServerRpc()
    {
        _componentsManager.animator.SetBool("Jump", true);
    }
    private IEnumerator JumpCancelDelay()
    {
        yield return new WaitForSeconds(_componentsManager.PlayerStats.timeInJump);

        if (_inJump == true)
        {
            _inJump = false;
        }
    }
    public override void FixedUpdateState()
    {
        if (!IsOwner) return;
        if (_inJump == false)
        {
            _StatesManager.SwitchState(PlayerStatesManager.PlayerStates.air);
        }
        else
        {
            MoveInAir(_componentsManager.inputScript.Walk.ReadValue<float>());
            AddJumpHeightHold();
        }
    }
    protected void AddJumpHeightHold()
    {
        if (_componentsManager.inputScript.Jump.IsPressed())
        {
            _componentsManager.playerRigidbody.AddForce(_componentsManager.PlayerStats.jumpHold * Vector2.up, ForceMode2D.Force);
        }
        else
        {
            _inJump = false;
        }
    }

    public override void ExitState()
    {
        if (!IsOwner) return;
        DisableEffectServerRpc();
        StopAllCoroutines();
     
    }
    [ServerRpc]
    private void DisableEffectServerRpc()
    {
       DisableEffectClientRpc();
    }

    [ClientRpc]
    private void DisableEffectClientRpc()
    {
        _jumpEffect.Stop();
    }
    protected virtual void Jump()
    {
        _inJump = true;
        _componentsManager.playerRigidbody.linearVelocityY = 0;
        _componentsManager.playerRigidbody.AddForce(_componentsManager.PlayerStats.jumpForce * Vector2.up, ForceMode2D.Impulse);
    }

    protected virtual void MoveInAir(float xDirection)
    {
        //_componentsManager.playerRigidbody.AddForce(_componentsManager.PlayerStats.airSpeed * xDirection * Vector2.right, ForceMode2D.Force);
        _componentsManager.playerRigidbody.linearVelocity = new Vector2(_componentsManager.PlayerStats.airSpeed * xDirection, _componentsManager.playerRigidbody.linearVelocity.y);
    }

    public override void UpdateState()
    {
        if (!IsOwner) return;
       
    }
}
