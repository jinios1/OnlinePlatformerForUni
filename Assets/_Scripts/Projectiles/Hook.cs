using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class Hook :NetworkBehaviour
{
    [SerializeField] private float _hookSpeed=5f;
    [SerializeField] private float _pullForce = 10f;

    [SerializeField] private LayerMask _hookLayers;

    private Rigidbody2D _hookBody;

    private PhysicsInteractions _playerPhysics;

    private Joint2D _joint;

    private bool _hooked=false;

     private LineRenderer _lineRenderer;

    private PlayerId _playerId;
    private bool started = false;
    private void Awake()
    {
        _hookBody = GetComponent<Rigidbody2D>();
        _lineRenderer = GetComponent<LineRenderer>();
        _joint = GetComponent<Joint2D>();

       _playerId = GetComponent<PlayerId>();

       
    }
    private void Start()
    {
        _playerPhysics = GameFlowManager.instance._players.Find(i => i.PlayerNumber.Value == _playerId.PlayerNumber.Value).GetComponent<PhysicsInteractions>();
        if (!IsOwner) return;
        _hookBody.linearVelocity = transform.right * _hookSpeed;
        started = true;
    }



    private void FixedUpdate()
    {
        if (!started) return;
   
        _lineRenderer.SetPosition(0, transform.position);
        _lineRenderer.SetPosition(1, _playerPhysics.transform.position);
        if (!IsOwner) return;
       
        if (_hooked)
        {
            _playerPhysics.AddForce((transform.position - _playerPhysics.transform.position).normalized * _pullForce,_playerPhysics.GetComponent<PlayerId>().PlayerNumber.Value, false);
        }
    }

   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsOwner||!IsSpawned) return;
        if ((_hookLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            if (_hooked)
            {
                PlayerId networkObj;
                if (collision.TryGetComponent<PlayerId>(out networkObj))
                {
                    if (networkObj.PlayerNumber.Value== _playerId.PlayerNumber.Value)
                    {
                     
                        _playerPhysics.SetVelocity(Vector2.zero, networkObj.PlayerNumber.Value);
                      
                        DespawnServerRpc();
                    }
                }
            }
            else
            {
                _hookBody.linearVelocity = Vector2.zero;
                
                _hooked = true;
            }
        }
    }
    [ServerRpc]
    private void DespawnServerRpc()
    {
        NetworkObject.Despawn(true);
    }
}
