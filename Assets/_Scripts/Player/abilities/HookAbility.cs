using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
[CreateAssetMenu(fileName ="hook ability",menuName ="Abilities/hook ability")]
public class HookAbility : AbilityAbstractSO
{
    [SerializeField] private NetworkObject _hookPrefab;
    [SerializeField] private NetworkObject _hookPrefabUltimate;
    [SerializeField] private LayerMask _playerLayers;
    public override void UseNormalAbility(PlayerComponentsManager playerComponentsManager)
    {
        Vector3 direction=(playerComponentsManager.playerCursor.GetAimPosition()-playerComponentsManager.transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        direction = new Vector3(0, 0, angle);
      
        OnlineSpawner.instance.SpawnObject(_hookPrefab.gameObject, playerComponentsManager.transform.position + (-playerComponentsManager.transform.position + playerComponentsManager.playerCursor.GetAimPosition()).normalized*1.5f,direction, playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
    }

    public override void UseSpecialAbility(PlayerComponentsManager playerComponentsManager)
    {
    Collider2D collider=  Physics2D.OverlapCircle(  playerComponentsManager.playerCursor.GetAimPosition(),2,_playerLayers);
        
      
            SpawnHookOnOtherPlayer(collider, Vector2.up);
           SpawnHookOnOtherPlayer(collider, Vector2.down);
            SpawnHookOnOtherPlayer(collider, Vector2.left);
            SpawnHookOnOtherPlayer(collider, Vector2.right);
        
    }

    private void SpawnHookOnOtherPlayer(Collider2D player,Vector3 directionShoot)
    {
        Vector3 direction = directionShoot;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        direction = new Vector3(0, 0, angle);
        OnlineSpawner.instance.SpawnObject(_hookPrefabUltimate.gameObject, player.transform.position + directionShoot*1.5f, direction, player.GetComponent<NetworkObject>().OwnerClientId,player.GetComponent<PlayerId>().PlayerNumber.Value);

    }
}
