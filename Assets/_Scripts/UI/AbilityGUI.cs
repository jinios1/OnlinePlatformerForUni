using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using Unity.Netcode;

using UnityEngine;
using UnityEngine.UI;

public class AbilityGUI : MonoBehaviour
{
  [SerializeField]  private Image _icon;
    [SerializeField] private Image _icon2;

    [SerializeField] private Image _untilUltimate;
    private AbilitySlot _playerSlot;



    [SerializeField] private ParticleSystem _SpecialAttackEffects;
    [SerializeField] private GameObject _specialAttackInput;
    [SerializeField] private GameObject _specialAttackGUI;

    [SerializeField] private Image _coolDown;
    private void Start()
    {

        StartCoroutine(LateStart());
       
        // Subscribe to updates for the client-owned slot
       
    }

    private IEnumerator LateStart()
    {
        yield return new WaitUntil(() => GameFlowManager.instance._players.Find(i => i.OwnerClientId == NetworkManager.Singleton.LocalClientId) != null);

        SetPlayerGUI(GameFlowManager.instance._players.Find(i => i.OwnerClientId == NetworkManager.Singleton.LocalClientId).NetworkObject);
    }
    private void SetPlayerGUI(NetworkObject player)
    {
        _playerSlot = player.GetComponent<AbilitySlot>();
        if (_playerSlot != null)
        {
            _playerSlot.AbilityUpdatedEvent += UpdateIcon;
            _playerSlot.AbilityUsedEvent += UpdateCount;
        }
    }
    private void OnDisable()
    {
      
  
        // Unsubscribe from updates for the client-owned slot
        _playerSlot.AbilityUpdatedEvent -= UpdateIcon;
        _playerSlot.AbilityUsedEvent -= UpdateCount;

    }
    private void Update()
    {
        _coolDown.fillAmount=1-math.clamp( _playerSlot.GetTimeSinceAbilityUsed()/_playerSlot.GetCoolDownTime(),0,1);
    }

    private void UpdateIcon(AbilityAbstractSO ability)
    {
        _icon.sprite = ability.iconNormalAbility;
        _icon2.sprite = ability.iconNormalAbility;
        int usesLeft = math.clamp((ability.UsesToUltimate - 0), 0, ability.UsesToUltimate);
        if (ability.HasUltimate)
        {
            _specialAttackGUI.SetActive(true);

            if (usesLeft >= 0)
                _untilUltimate.fillAmount = (float)usesLeft / (float)ability.UsesToUltimate;

            if (usesLeft == 0)
            {
                _SpecialAttackEffects.Play();
                _specialAttackInput.SetActive(true);
            }
            else
            {
                _SpecialAttackEffects.Stop();
                _specialAttackInput.SetActive(false);
            }
        }
        else
        {
           _specialAttackGUI.SetActive(false);
        }
    }
    private void UpdateCount(AbilityAbstractSO ability, int uses)
    {

        int usesLeft = math.clamp((ability.UsesToUltimate - uses), 0, ability.UsesToUltimate);
        if (ability.HasUltimate)
        {
            _specialAttackGUI.SetActive(true);

            if (usesLeft >= 0)
                _untilUltimate.fillAmount = (float)usesLeft / (float)ability.UsesToUltimate;

            if (usesLeft == 0)
            {
                _SpecialAttackEffects.Play();
                _specialAttackInput.SetActive(true);
            }
            else
            {
                _SpecialAttackEffects.Stop();
                _specialAttackInput.SetActive(false);
            }
        }
        else
        {
            _specialAttackGUI.SetActive(false);
        }
    }

 


}
