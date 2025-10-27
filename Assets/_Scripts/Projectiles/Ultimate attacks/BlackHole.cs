using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class BlackHole : NetworkBehaviour
{
    [SerializeField] private float _force=20f;

    [SerializeField] private float _StunRadius = 4f;

    private List<PhysicsInteractions> _players=new List<PhysicsInteractions>();

    [SerializeField] private LayerMask _playerLayerMask;
  [SerializeField]  private bool _hitOwner=true;

    [SerializeField] private float _SuckRange = 10f;
    private PlayerId _playerId;
    private void Awake()
    {
        _playerId = GetComponent<PlayerId>();
    }
    private void Start()
    {
        if (!IsServer) return;
        foreach (var player in GameFlowManager.instance._players)
        {
            _players.Add(player.GetComponent<PhysicsInteractions>());
        }
    }
    private void FixedUpdate()
    {
        if (!IsServer) return;
        if (_SuckRange == 0)
        {
            foreach (PhysicsInteractions player in _players)
            {
                if (!_hitOwner && player.GetComponent<PlayerId>().teamNumber.Value==_playerId.teamNumber.Value) continue;
                player.AddForce(_force * (transform.position - player.transform.position).normalized, player.GetComponent<PlayerId>().PlayerNumber.Value, false);
            }
        }
        else
        {
            CheckSuckingRange();
        }
        CheckCircle();
    }
    private void CheckSuckingRange()
    {
        Collider2D[] players = Physics2D.OverlapCircleAll(transform.position, _SuckRange, _playerLayerMask);

        foreach (var player in players)
        {

            if (!_hitOwner && player.GetComponent<PlayerId>().teamNumber.Value != _playerId.teamNumber.Value) continue;
            player.GetComponent<PhysicsInteractions>().AddForce(_force * (transform.position - player.transform.position).normalized, player.GetComponent<PlayerId>().PlayerNumber.Value, false);
        }
    }
    private void CheckCircle()
    {
        Collider2D[] players = Physics2D.OverlapCircleAll(transform.position, _StunRadius, _playerLayerMask);

        foreach(var player in players)
        {
          
            if (!_hitOwner && player.GetComponent<PlayerId>().teamNumber.Value!=_playerId.teamNumber.Value) continue;
            player.GetComponent<HealthScript>().GetKnockDown(1);
        }
    }

    private void OnDrawGizmos()
    {
      Gizmos.color=  Color.red;

        Gizmos.DrawWireSphere(transform.position, _StunRadius);
    }
}
