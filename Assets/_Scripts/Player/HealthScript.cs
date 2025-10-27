using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class HealthScript : NetworkBehaviour
{
    [field: SerializeField] public int maxHealth { get; private set; } = 100;
    private NetworkVariable<int> _currentHealth = new NetworkVariable<int>();

    public event Action<int> OnDamageTaken;
    public event Action<int> OnHealed;
    public event Action<NetworkObject> OnDied;

    [SerializeField] private GameObject _reviveEffectPrefab;

    private PlayerComponentsManager _componentsManager;

    [SerializeField] private AudioClip _hurtSound;
    private void Start()
    {
        _componentsManager = GetComponent<PlayerComponentsManager>();
        if (IsServer)
        {
            _currentHealth.Value = maxHealth; 
        }
        OnlineSpawner.instance.SpawnObject(_reviveEffectPrefab, transform.position, Vector3.zero);
    }
    private void OnEnable()
    {
        OnDied += Revive;
        _currentHealth.OnValueChanged += HandleHealthChanged;
    }
    private void OnDisable()
    {
        OnDied -= Revive;
        _currentHealth.OnValueChanged -= HandleHealthChanged;
    }
    private void Revive(NetworkObject player)
    {
        player.GetComponent<PlayerStatesManager>().SwitchState(PlayerStatesManager.PlayerStates.hurt);
        player.GetComponent<HealthScript>().Heal(maxHealth);
        player.GetComponent<AbilitySlot>().UpdateAbility();
        LevelManager.Instance.currentLevel.MovePlayer(player);
        player.GetComponent<PlayerStatesManager>().SwitchState(PlayerStatesManager.PlayerStates.idle);
        OnlineSpawner.instance.SpawnObject(_reviveEffectPrefab, transform.position, Vector3.zero);
    }
    private void HandleHealthChanged(int oldValue, int newValue)
    {
        if (newValue < oldValue)
        {
            OnDamageTaken?.Invoke(newValue); 
        }
        else if (newValue > oldValue)
        {
            OnHealed?.Invoke(newValue); 
        }

        if (newValue <= 0)
        {
            OnDied?.Invoke(this.NetworkObject);
         
  
        }
        HandleHealthChangedClientRpc(oldValue, newValue);
    }
    [ClientRpc]
    private void HandleHealthChangedClientRpc(int oldValue, int newValue)
    {
        if (IsServer) return;
        if (newValue < oldValue)
        {
            OnDamageTaken?.Invoke(newValue);
        }
        else if (newValue > oldValue)
        {
            OnHealed?.Invoke(newValue);
        }

        if (newValue <= 0)
        {
            OnDied?.Invoke(this.NetworkObject);
           
        }
    }
    [ServerRpc(RequireOwnership =false)]
    public void TakeDamageServerRpc(int damage, int player)
    {
        if (GetComponent<PlayerId>().PlayerNumber.Value !=player) return;
        if (_currentHealth.Value <= 0) return;
        PlayHurtSoundClientRpc();
        _currentHealth.Value = _currentHealth.Value - damage;

    
    }
   
    [ClientRpc]
    private void PlayHurtSoundClientRpc()
    {
        AudioManager.audioManager.PlaySound(_hurtSound);
        if (IsOwner)
        {
            CameraEffectsScript.instance.ShakeCameraForSeconds(1, 1, 0.1f);
        }
    }
    [ServerRpc(RequireOwnership = false)]
    public void HealServerRpc(int healAmount)
    {
    

        _currentHealth.Value = _currentHealth.Value + healAmount;
        if (_currentHealth.Value > maxHealth)
        {
            _currentHealth.Value = maxHealth;
        }
    }
    
    public void TakeDamage(int damage, int player)
    {
    
        TakeDamageServerRpc(damage,player);
      
    }
    public void GetKnockDown(float delay)
    {
        GetComponent<PlayerStatesManager>().SwitchStateBackToBack(delay, PlayerStatesManager.PlayerStates.hurt, PlayerStatesManager.PlayerStates.idle,OwnerClientId);
    }
   
    public void Heal(int healAmount)
    {

        HealServerRpc(healAmount);
        
    }

}
