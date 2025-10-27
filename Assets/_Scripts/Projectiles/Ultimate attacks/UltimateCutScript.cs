using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class UltimateCutScript : NetworkBehaviour
{
    [SerializeField] private CutAbility _cutAbility;
    private PlayerId _playerId;
    private void Awake()
    {
        _playerId = GetComponent<PlayerId>();
    }
    private void Start()
    {
        if (!IsOwner) return;
        GlobalLightingController.Instance.SetNewColor(_cutAbility.ultimateLightColor, _cutAbility.ultimateAttackTransition);
        StartCoroutine(SpawnAttacksUntilTimeRunOut());
        CameraEffectsScript.instance.ShakeCameraForSeconds(3, 3, _cutAbility.UltimateTime);
    }

    private IEnumerator SpawnAttacksUntilTimeRunOut()
    {
        yield return new WaitForSeconds(_cutAbility.ultimateAttackTransition);
        double startTime = NetworkManager.ServerTime.Time;
        while (NetworkManager.ServerTime.Time - startTime < _cutAbility.UltimateTime)
        {
            Debug.Log(NetworkManager.ServerTime.Time - startTime);

            foreach (var player in GameFlowManager.instance._players)
            {
                if (player.teamNumber.Value == _playerId.teamNumber.Value) continue;
              
                OnlineSpawner.instance.SpawnObject(_cutAbility._UltimateCutPrefab.gameObject, player.transform.position, new Vector3(0, 0, Random.Range(0, 359)),NetworkObject.OwnerClientId,_playerId.PlayerNumber.Value);
            }

            yield return new WaitForSeconds(_cutAbility.TimeBetweenUltimateCuts);
        }
        DespawnServerRpc();
        GlobalLightingController.Instance.SetInitialColor(_cutAbility.ultimateAttackTransition);
    }
    [ServerRpc]
   private void DespawnServerRpc()
    {

        NetworkObject.Despawn(true);
    }
}
