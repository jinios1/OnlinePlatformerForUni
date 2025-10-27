using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UIElements.Experimental;
public class GlobalAbilityManager : NetworkBehaviour
{
    [SerializeField] private AbilityListSO _abilitiesAll;

    [field: SerializeField] private AbilityListSO _abilitiesCurrentRun;

  
    private void Start()
    {
        if (!IsServer) return;
        if (LobbySettings.RandomAbilityEachRound)
        {
            LevelManager.Instance.OnLevelChanged += SetAbilities; 
        }
        _abilitiesCurrentRun = _abilitiesAll;

    }

 
    private void OnDisable()
    {
        LevelManager.Instance.OnLevelChanged -= SetAbilities;
    }
    private void SetAbilities()
    {
        int[] indexes=new int[GameFlowManager.instance._players.Count];
        for (int i = 0; i <indexes.Length; i++) {

         indexes[i] =_abilitiesAll.abilities.IndexOf ( SetAbility());
        }
        SetAbilityForPlayerClientRpc(indexes);
    }

    public AbilityAbstractSO SetAbility()
    {

        float totalWeight = 0f;

        // Calculate total weight
        foreach (var ability in _abilitiesCurrentRun.abilities)
        {
            totalWeight += ability.rarity; // Assuming "rarity" is the weight for the ability
        }

        // Generate a random value between 0 and totalWeight
        float randomValue = UnityEngine.Random.Range(0, totalWeight);

        // Find the ability corresponding to the random value
        float cumulativeWeight = 0f;
        foreach (var ability in _abilitiesCurrentRun.abilities)
        {
            cumulativeWeight += ability.rarity;
            if (randomValue <= cumulativeWeight)
            {
               return ability;
           
            }
        }
        return null;

    }
    [ClientRpc]
    private void SetAbilityForPlayerClientRpc(int[] indexes)
    {
      AbilitySlot slot=  GameFlowManager.instance._players.Find(i => i.OwnerClientId == NetworkManager.LocalClientId).GetComponent<AbilitySlot>();

        slot.UpdateAbility(_abilitiesAll.abilities[indexes[slot.GetComponent<PlayerId>().PlayerNumber.Value]]);
    }
}
