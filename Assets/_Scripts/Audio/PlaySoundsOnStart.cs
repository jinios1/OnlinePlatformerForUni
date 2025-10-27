using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlaySoundsOnStart : NetworkBehaviour
{
    [SerializeField] private AudioClip _soundOnStart;

    [SerializeField] private AudioClip _SoundOnDestroy;

    [SerializeField] private Vector2 _pitchChange;
    void Start()
    {
      if (IsServer)
        {
            PlaySoundClientRpc();
        }
    }
    [ClientRpc]
    private void PlaySoundClientRpc()
    {if (_soundOnStart != null)
        {
            if (_pitchChange != Vector2.zero)
            {
                AudioManager.audioManager.PlaySoundWithPitch(_soundOnStart, _pitchChange);
            }
            else
                AudioManager.audioManager.PlaySound(_soundOnStart);
        }
 
    }
   public override void OnDestroy()
    {
        base.OnDestroy();
        if (IsServer)
        {
            PlaySoundClientRpc();
        }
    }
    [ClientRpc]
    private void PlayDestroySoundClientRpc()
    {
        if (_SoundOnDestroy != null)
        {
            if (_soundOnStart != null)
            {
                if (_pitchChange != Vector2.zero)
                {
                    AudioManager.audioManager.PlaySoundWithPitch(_SoundOnDestroy, _pitchChange);
                }
            }
            else
                AudioManager.audioManager.PlaySound(_SoundOnDestroy);
        }
      
    }
}
