using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class Boomerang : NetworkBehaviour
{
    [SerializeField] private float _Speed=8f;

    [SerializeField] private float _distance=9f;

    private Rigidbody2D _boomerangRigidbody;

    private bool _goingForward = true;

    private Vector3 _startingPosition;

    private Transform _targetBack;

    [SerializeField] private float _rotationSpeed=1f;

    private PlayerId _playerId;
    private bool started = false;
    private void Awake()
    {
        _boomerangRigidbody = GetComponent<Rigidbody2D>();
        _playerId=GetComponent<PlayerId>();
      
    }
    private void Start()
    {
        if (!IsOwner) return;
        _targetBack = GameFlowManager.instance._players.Find(i => i.GetComponent<PlayerId>().PlayerNumber.Value == GetComponent<PlayerId>().PlayerNumber.Value).transform;
        _startingPosition = transform.position;
        _boomerangRigidbody.linearVelocity = _Speed * transform.right;
        started = true;
    }
    
 //   private IEnumerator DelayUntilGetPlayerNumber()
  //  {

  //  }
    private void FixedUpdate()
    {
        if (!started) return;
        if (!IsOwner) return;
        transform.Rotate(new Vector3(0, 0, _rotationSpeed));
        if (Vector3.Distance(_startingPosition, transform.position) >= _distance)
        {
            _goingForward = false;
        }

        if (!_goingForward)
        {
            _boomerangRigidbody.linearVelocity =_Speed* (_targetBack.position - transform.position).normalized;

            if (Vector3.Distance(_targetBack.position, transform.position) <= 3)
            {
                DespawnServerRpc();
            }
        }
    }
    [ServerRpc(RequireOwnership = true)]
    private void DespawnServerRpc()
    {
        NetworkObject.Despawn(true);
    }

}
