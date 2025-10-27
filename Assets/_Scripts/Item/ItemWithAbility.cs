using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ItemWithAbility : NetworkBehaviour
{
   private AbilityAbstractSO abilitySO;

  [SerializeField] private  AbilityListSO _allAbilities;

    [SerializeField] private GameObject _inputDisplay;
    public AbilityAbstractSO GetAbility()
    {
      

        if (abilitySO == null)
        {
            SetAbility();
        }
       
        return abilitySO;
    }
    public void Despawn()
    {
        if (!IsServer)
            DestroyServerRpc();
        else
        {
            NetworkObject.Despawn(true);
        }
    }
    private void Start()
    {
        if (IsServer)
            SetAbilityServerRpc();
    }
    [ServerRpc(RequireOwnership =false)]
    private void DestroyServerRpc()
    {
        NetworkObject.Despawn(true);
    }
    public void SetAbility()
    {

        float totalWeight = 0f;

        // Calculate total weight
        foreach (var ability in _allAbilities.abilities)
        {
            totalWeight += ability.rarity; // Assuming "rarity" is the weight for the ability
        }

        // Generate a random value between 0 and totalWeight
        float randomValue = UnityEngine.Random.Range(0, totalWeight);

        // Find the ability corresponding to the random value
        float cumulativeWeight = 0f;
        foreach (var ability in _allAbilities.abilities)
        {
            cumulativeWeight += ability.rarity;
            if (randomValue <= cumulativeWeight)
            {
                abilitySO = ability;
                break;
            }
        }


    }
    [ServerRpc(RequireOwnership =false)]
    private void SetAbilityServerRpc()
    {
        float totalWeight = 0f;

        // Calculate total weight
        foreach (var ability in _allAbilities.abilities)
        {
            totalWeight += ability.rarity; // Assuming "rarity" is the weight for the ability
        }

        // Generate a random value between 0 and totalWeight
        float randomValue = UnityEngine.Random.Range(0, totalWeight);

        // Find the ability corresponding to the random value
        float cumulativeWeight = 0f;
        foreach (var ability in _allAbilities.abilities)
        {
            cumulativeWeight += ability.rarity;
            if (randomValue <= cumulativeWeight)
            {
                abilitySO = ability;
                break;
            }
        }
       
        

        SetAbilityClientRpc(_allAbilities.abilities.IndexOf(abilitySO));
    }

    public void DisplayInput()
    {
        _inputDisplay.SetActive(true);
    }
    public void HideInput()
    {
        _inputDisplay?.SetActive(false);
    }
    [ClientRpc]
    private void SetAbilityClientRpc(int id)
    {
        abilitySO = _allAbilities.abilities[id];
    }
}
