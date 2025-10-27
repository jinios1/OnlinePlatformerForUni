using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class StraightProjectile : NetworkBehaviour
{
    [SerializeField] private float _speed=5f;

    [SerializeField] private bool destroyOnCollision = false;

    [SerializeField] private LayerMask _playerLayers;

    private Rigidbody2D _rigidbodyProjectile;

    [SerializeField] private float _timeBeforeLaunch = 0f;

    private PlayerId _playerId;
    private void Awake()
    {
        _playerId = GetComponent<PlayerId>();
        _rigidbodyProjectile = GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        if (!IsOwner) return;
        if (_timeBeforeLaunch == 0)
        {
            _rigidbodyProjectile.linearVelocity = _speed * transform.right;
        }
        else
        {
            StartCoroutine(DelayStart());
        }
    }
    private IEnumerator DelayStart()
    {
        yield return new WaitForSeconds(_timeBeforeLaunch);
        _rigidbodyProjectile.linearVelocity = _speed * transform.right;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsOwner) return;
        if ((_playerLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            if (collision.GetComponent<PlayerId>().teamNumber.Value == _playerId.teamNumber.Value) return;
            if (destroyOnCollision)
                DestroyServerRpc();
        }
    }
    [ServerRpc]
    private void DestroyServerRpc()
    {
        NetworkObject.Despawn(true);
    }
}
