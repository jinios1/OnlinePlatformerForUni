using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName ="Energy ability",menuName ="Abilities/Energy ability")]
public class EnergyAbility : AbilityAbstractSO
{
    [SerializeField] private NetworkObject _normalPrefab;
    [SerializeField] private Lightning _beamUltimate;

    [SerializeField] private float _knockbackForce = 15f;
    public override void UseNormalAbility(PlayerComponentsManager playerComponentsManager)
    {
        Vector3 direction = (playerComponentsManager.playerCursor.GetAimPosition() - playerComponentsManager.transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        direction = new Vector3(0, 0, angle);
        OnlineSpawner.instance.SpawnObject(_normalPrefab.gameObject, playerComponentsManager.transform.position + (-playerComponentsManager.transform.position + playerComponentsManager.playerCursor.GetAimPosition()).normalized * 2f, direction, playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
    
     
        playerComponentsManager.PlayerPhysics.AddForce(-(playerComponentsManager.playerCursor.GetAimPosition() - playerComponentsManager.transform.position).normalized * _knockbackForce, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value, true);
    }

    public override void UseSpecialAbility(PlayerComponentsManager playerComponentsManager)
    {
        Lightning lightning = Instantiate(_beamUltimate, playerComponentsManager.transform.position, Quaternion.identity);
        lightning.SetUpLightning(playerComponentsManager.playerCursor.GetAimPosition()+(playerComponentsManager.playerCursor.GetAimPosition()-playerComponentsManager.transform.position).normalized*10f);
        lightning.GetComponent<PlayerId>().SetPlayerId(playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
        lightning.GetComponent<PlayerId>().SetPlayerTeam(playerComponentsManager.GetComponent<PlayerId>().teamNumber.Value);
        lightning.NetworkObject.SpawnWithOwnership(playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, true);
       
        playerComponentsManager.PlayerHealth.GetKnockDown(4);
    }

    
}
