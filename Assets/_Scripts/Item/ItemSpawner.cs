using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ItemSpawner : NetworkBehaviour
{
    [SerializeField] private Transform[] _ItemSpots;

    private float _timer;

    [SerializeField] private GameObject _itemPrefab;

    [SerializeField] private float _delayBetweenSpawns=5f;


   
    private void Update()
    {
        if (!IsServer) return;
        if (LobbySettings.RandomAbilityEachRound == true) return;
      
        if (Time.time - _timer >= _delayBetweenSpawns)
        {
            SpawnItem();
        }
    }
    private void SpawnItem()
    {
        if (!IsServer) return;
        if (_ItemSpots.Length <= 0) return;
     int spot = UnityEngine.Random.Range(0, _ItemSpots.Length);
        
        OnlineSpawner.instance.SpawnObject(_itemPrefab, _ItemSpots[spot].position, Vector3.zero);

        _timer = Time.time;
    }
}
