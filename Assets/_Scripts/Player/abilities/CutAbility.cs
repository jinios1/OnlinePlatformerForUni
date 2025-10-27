using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName = "CutAbilitySO", menuName = "Abilities/Cut Ability")]
public class CutAbility : AbilityAbstractSO
{
    [SerializeField] private NetworkObject _CutPrefab;
    [SerializeField] private NetworkObject _ultimatePrefab;
    [field: SerializeField] public NetworkObject _UltimateCutPrefab;
    [field:SerializeField] public Color ultimateLightColor { get; private set; } = Color.red;
    [field: SerializeField] public float UltimateTime { get; private set; } = 5f;

    [field: SerializeField] public float TimeBetweenUltimateCuts { get; private set; } = 0.5f;
    [field: SerializeField] public float ultimateAttackTransition { get; private set; } = 0.5f;
    public override void UseNormalAbility(PlayerComponentsManager playerComponentsManager)
    {
      
    OnlineSpawner.instance.SpawnObject(_CutPrefab.gameObject, playerComponentsManager.playerCursor.GetAimPosition(),new Vector3(0,0,Random.Range(0,360)),playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId,playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
    }

    public override void UseSpecialAbility(PlayerComponentsManager playerComponentsManager)
    {
        OnlineSpawner.instance.SpawnObject(_ultimatePrefab.gameObject, playerComponentsManager.transform.position, Vector3.zero, playerComponentsManager.GetComponent<NetworkObject>().OwnerClientId, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
    }
}
