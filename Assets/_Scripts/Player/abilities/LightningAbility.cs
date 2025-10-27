using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName ="Lightning ability",menuName ="Abilities/Lightning ability")]
public class LightningAbility : AbilityAbstractSO
{
    [SerializeField] private Lightning _prefab;
    [SerializeField] private Lightning _UltimatePrefab;
    public override void UseNormalAbility(PlayerComponentsManager playerComponentsManager)
    {
    Lightning lightning=    Instantiate(_prefab, playerComponentsManager.transform.position, Quaternion.identity);
        lightning.GetComponent<PlayerId>().SetPlayerId(playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
        lightning.GetComponent<PlayerId>().SetPlayerTeam(playerComponentsManager.GetComponent<PlayerId>().teamNumber.Value);
        lightning.SetUpLightning(playerComponentsManager.playerCursor.GetAimPosition());
     
     lightning.NetworkObject.SpawnWithOwnership(playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, true);
     

    }

    public override void UseSpecialAbility(PlayerComponentsManager playerComponentsManager)
    {
      
        foreach(var player in GameFlowManager.instance._players)
        {
            if (player.teamNumber.Value==playerComponentsManager.GetComponent<PlayerId>().teamNumber.Value) continue;

            Lightning lightning = Instantiate(_UltimatePrefab, player.transform.position+Vector3.up*10f, Quaternion.identity);
            lightning.GetComponent<PlayerId>().SetPlayerId(playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
            lightning.GetComponent<PlayerId>().SetPlayerTeam(playerComponentsManager.GetComponent<PlayerId>().teamNumber.Value);
            lightning.SetUpLightning(player.transform.position-Vector3.up*5);
            lightning.NetworkObject.SpawnWithOwnership(playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, true);
        }

    }
}
