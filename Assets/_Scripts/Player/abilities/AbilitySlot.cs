using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class AbilitySlot : NetworkBehaviour
{
    [SerializeField] private AbilityAbstractSO _ability;

    [SerializeField] private AbilityAbstractSO _standartAbility;

    protected float _CoolDown;

    protected float _timer;

    protected int _abilityTimesUsed;

    protected bool _canUseAbility;

    protected bool _abilityBlocked=false;

    public event Action<AbilityAbstractSO,int> AbilityUsedEvent;

    public event Action<AbilityAbstractSO> UltimateUsedEvent;
    public event Action<AbilityAbstractSO> AbilityUpdatedEvent;

    

    private PlayerComponentsManager _components;

    [SerializeField] private AbilityListSO _allAbilities;
    protected virtual void Awake()
    {
       _components = GetComponent<PlayerComponentsManager>();
 
    }
    private void Start()
    {
   
        _ability = _standartAbility;
        _CoolDown = _standartAbility.CoolDown;
        AbilityUpdatedEvent?.Invoke(_standartAbility);
        if (!IsOwner) return;
        _components.inputScript.Attack.performed += AbiltiyInput;
        _components.inputScript.UltimateAttack.performed += UltimateAbiltiyInput;
        
    }

    private void OnDisable()
    {
        if (!IsOwner) return;
        _components.inputScript.Attack.performed -= AbiltiyInput;
        _components.inputScript.UltimateAttack.performed -= UltimateAbiltiyInput;
    }
    public AbilityAbstractSO GetAbilitySO()
    {
        if (_ability!=null)
        return _ability;
        return _standartAbility;
    }
    private void AbiltiyInput(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;
        UseAbility();
    }
    private void UltimateAbiltiyInput(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;
        if (_abilityTimesUsed>=_ability.UsesToUltimate)
        UseUltimate();
    }
    public void UpdateAbility(AbilityAbstractSO ability)
    {
        if (!IsOwner) return;
        Debug.Log(ability);
        _ability = ability;
        _CoolDown = _ability.CoolDown;
        _abilityTimesUsed = 0;
        AbilityUpdatedEvent?.Invoke(ability);
        UpdateAbilityServerRpc(_allAbilities.abilities.IndexOf(ability));
    }
    public float GetCoolDownTime()
    {
        return _ability.CoolDown;
    }
    public float GetTimeSinceAbilityUsed()
    {
        return Time.time - _timer;
    }
    public void UpdateAbility()
    {
        if (!IsOwner) return;

        _ability = _standartAbility;
        _CoolDown = _ability.CoolDown;
        _abilityTimesUsed = 0;
        AbilityUpdatedEvent?.Invoke(_standartAbility);
        AbilityUsedEvent?.Invoke(_ability, _abilityTimesUsed);
        if (!IsServer)
        UpdateAbilityServerRpc(_allAbilities.abilities.IndexOf(_standartAbility));
    }
    [ServerRpc]
    private void UpdateAbilityServerRpc(int id)
    {
        _abilityTimesUsed = 0;
        _ability = _allAbilities.abilities[id];
        _CoolDown = _ability.CoolDown;
        AbilityUpdatedEvent?.Invoke(_ability);
        AbilityUsedEvent?.Invoke(_ability, _abilityTimesUsed);
    }
    public void UseUltimate()
    {
        if (!IsOwner) return;
        if (_ability != null)
        {
            if (IsServer)
            {
                _ability.UseSpecialAbility(_components);
            }
            else
            UseUltimateServerRpc();
            UltimateUsedEvent?.Invoke(_ability);
            UpdateAbility(_standartAbility);
        }
    }
    [ServerRpc]
    private void UseUltimateServerRpc()
    {
        _ability.UseSpecialAbility(_components);
    }
    public void UseAbility()
    {
        if (!IsOwner) return;
   
        if (Time.time - _timer >= _CoolDown&&_ability!=null)
        {

            if (IsServer)
            {
                _ability.UseNormalAbility(_components);
                _abilityTimesUsed++;
            }
            else
            {
                _abilityTimesUsed++;
                UseAbilityServerRpc(NetworkObject.OwnerClientId);
            }
            _timer = Time.time;

            AbilityUsedEvent?.Invoke(_ability,_abilityTimesUsed);
        }
    }

 
    [ServerRpc]
    private void UseAbilityServerRpc(ulong userId)
    {
        
        AbilityUsedEvent?.Invoke(_ability, _abilityTimesUsed);
        //    if (NetworkObject.OwnerClientId != userId) return;
        _ability.UseNormalAbility(_components);
    }
   
}
