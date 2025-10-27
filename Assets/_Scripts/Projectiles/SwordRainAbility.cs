using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;

public class SwordRainAbility : NetworkBehaviour
{

    [SerializeField] private NetworkObject _toSpawn;

    [SerializeField] private float _spawnDelay;

    [SerializeField] private float _timeSpawning;

    [SerializeField] private float _timeBeforeSpawning=0.5f;

    [SerializeField] private float _maxDistanceSpawn=5f;

    PlayerId _playerId;
    private void Awake()
    {
        _playerId = GetComponent<PlayerId>();
    }
    private void Start()
    {
        if (!IsOwner) return;
        StartCoroutine(SpawnAttacksUntilTimeRunOut());
    }

    private IEnumerator SpawnAttacksUntilTimeRunOut()
    {
        yield return new WaitForSeconds(_timeBeforeSpawning);
        double startTime = NetworkManager.ServerTime.Time;
        while (NetworkManager.ServerTime.Time - startTime < _timeSpawning)
        {
           

            foreach (var player in GameFlowManager.instance._players)
            {
                if (_playerId.PlayerNumber.Value==player.PlayerNumber.Value) continue;

                float offset = 0;
                float xOffset =UnityEngine.Random.Range(-_maxDistanceSpawn, _maxDistanceSpawn);
                
                offset =math.abs( xOffset);

             
                float yOffset = UnityEngine.Random.Range(-_maxDistanceSpawn+offset, _maxDistanceSpawn-offset);
                Vector3 spawnOffset = new Vector3(xOffset,yOffset);
                Vector3 direction = (player.transform.position - (player.transform.position + spawnOffset)).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                direction = new Vector3(0, 0, angle);
                OnlineSpawner.instance.SpawnObject(_toSpawn.gameObject, player.transform.position+spawnOffset,direction,NetworkObject.OwnerClientId,_playerId.PlayerNumber.Value);
            }

            yield return new WaitForSeconds(_spawnDelay);
        }
        DespawnServerRpc();
      
    }
    [ServerRpc]
    private void DespawnServerRpc()
    {

        NetworkObject.Despawn(true);
    }
}
