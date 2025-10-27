using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class HitBoxScript : NetworkBehaviour
{
    [SerializeField] private int _damage;

    [SerializeField] private float _knockback;

    [SerializeField] private LayerMask _damageLayers;

    [SerializeField] private float _knockDownTime;

    [SerializeField] private bool _hitOwner = false;

    [SerializeField] private bool hitOnStay=false;
    private double _timer;
    [SerializeField] private bool _destroyOnHit = true;
    private PlayerId _playerId;
    private void Awake()
    {
        _playerId = GetComponent<PlayerId>();
    }
    private void Damage(HealthScript healthScript,Vector2 relativeDirection,ulong hitId)
    {
        if (healthScript.GetComponent<PlayerId>().teamNumber == _playerId.teamNumber) return;
        healthScript.TakeDamage(_damage, healthScript.GetComponent<PlayerId>().PlayerNumber.Value);
        healthScript.GetComponent<PhysicsInteractions>().AddForce(_knockback * relativeDirection.normalized, healthScript.GetComponent<PlayerId>().PlayerNumber.Value, true);
        if (_knockDownTime > 0)
        {
            healthScript.GetKnockDown(_knockDownTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsServer) return;
        if ((_damageLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            Debug.Log(collision.gameObject.GetComponent<PlayerId>().teamNumber.Value);
            if (_hitOwner==false&&collision.GetComponent<PlayerId>().teamNumber.Value==_playerId.teamNumber.Value) return;

           Damage(collision.GetComponent<HealthScript>(),(collision.transform.position-transform.position).normalized,collision.GetComponent<NetworkObject>().OwnerClientId);
            if (_destroyOnHit)
            {
                NetworkObject.Despawn(true);
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!IsServer||!hitOnStay) return;
        if ((_damageLayers.value & (1 << collision.gameObject.layer)) > 0)
        {
            if (NetworkManager.ServerTime.Time - _timer >= 0.2f)
            {
                _timer = NetworkManager.ServerTime.Time;
                if (_hitOwner == false && collision.GetComponent<PlayerId>().teamNumber.Value==_playerId.teamNumber.Value) return;

                Damage(collision.GetComponent<HealthScript>(), (collision.transform.position - transform.position).normalized, collision.GetComponent<NetworkObject>().OwnerClientId);
            }
        }
    }
}
