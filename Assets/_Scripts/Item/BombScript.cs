using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class BombScript : NetworkBehaviour
{
    [SerializeField] private GameObject _prefabExplosion;

    [SerializeField] private float _timeForDetonation;


    private void Start()
    {
        if (!IsServer) return;

        StartCoroutine(TimerForExplosion());
    }
    private IEnumerator TimerForExplosion()
    {
        yield return new WaitForSeconds(_timeForDetonation);
        OnlineSpawner.instance.SpawnObject(_prefabExplosion, transform.position, Vector3.zero);
        NetworkObject.Despawn(true);
    }
}
