using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName ="Projectile type ability",menuName ="Abilities/Projectile ability")]
public class SimpleSpawnProjectileAbility : AbilityAbstractSO
{
    [SerializeField] private GameObject _normalProjectile;

    [SerializeField] private GameObject _ultimateProjectile;

    [SerializeField] private bool _spawnNormalAtCursor=false;

    [SerializeField] private bool _SpawnUltimateAtCursor = true;
    public override void UseNormalAbility(PlayerComponentsManager playerComponentsManager)
    {
        if (_spawnNormalAtCursor)
        {
            OnlineSpawner.instance.SpawnObject(_normalProjectile, playerComponentsManager.playerCursor.GetAimPosition(), Vector3.zero, playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
        }
        else
        {
            Vector3 direction = (playerComponentsManager.playerCursor.GetAimPosition() - playerComponentsManager.transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            direction = new Vector3(0, 0, angle);

            OnlineSpawner.instance.SpawnObject(_normalProjectile, playerComponentsManager.transform.position + (-playerComponentsManager.transform.position + playerComponentsManager.playerCursor.GetAimPosition()).normalized * 1.5f, direction, playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);

        }
    }

    public override void UseSpecialAbility(PlayerComponentsManager playerComponentsManager)
    {
        if (_SpawnUltimateAtCursor)
        {
            OnlineSpawner.instance.SpawnObject(_ultimateProjectile, playerComponentsManager.playerCursor.GetAimPosition(), Vector3.zero, playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
        }
        else
        {
            Vector3 direction = (playerComponentsManager.playerCursor.GetAimPosition() - playerComponentsManager.transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            direction = new Vector3(0, 0, angle);

            OnlineSpawner.instance.SpawnObject(_ultimateProjectile, playerComponentsManager.transform.position + (-playerComponentsManager.transform.position + playerComponentsManager.playerCursor.GetAimPosition()).normalized * 1.5f, direction, playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);

        }

    }
}
