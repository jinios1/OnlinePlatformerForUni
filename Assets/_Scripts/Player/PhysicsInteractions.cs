using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PhysicsInteractions :NetworkBehaviour
{
    private PlayerComponentsManager _playerComponents;

    [SerializeField] private float _maxSpeed;
 
    private PlayerId _playerId;
    private void Awake()
    {
        _playerComponents = GetComponent<PlayerComponentsManager>();
        _playerId = GetComponent<PlayerId>();
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;

        if (_playerComponents.playerRigidbody.linearVelocity.magnitude > _maxSpeed)
        {
            _playerComponents.playerRigidbody.linearVelocity = _maxSpeed*_playerComponents.playerRigidbody.linearVelocity.normalized ;
        }
        UpdateVelocityOnServerRpc(_playerComponents.playerRigidbody.linearVelocity);
    }
    [ServerRpc]
    private void UpdateVelocityOnServerRpc(Vector2 velocity)
    {
        _playerComponents.playerRigidbody.linearVelocity = velocity;
    }
    public void AddForce(Vector2 force, int playerId, bool impulse)
    {
        Debug.Log("called add force");
        AddForceServerRpc(force, playerId, impulse);
    }
    [ServerRpc(RequireOwnership =false)]
   private void AddForceServerRpc(Vector2 force, int playerId, bool impulse)
    {
        AddForceClientRpc(force, playerId, impulse);
    }
    public void SetVelocity(Vector2 velocity, int playerId)
    {

        SetVelocityServerRpc(velocity, playerId);
    }
    [ServerRpc(RequireOwnership =false)]
    public void SetVelocityServerRpc(Vector2 velocity, int playerId)
    {

        SetVelocityClientRpc(velocity, playerId);
    }
    [ClientRpc]
    private void SetVelocityClientRpc(Vector2 velocity, int playerId)
    {
        if (playerId != _playerId.PlayerNumber.Value) return;
        _playerComponents.playerRigidbody.linearVelocity = velocity;
    }
    [ClientRpc]
    private void AddForceClientRpc(Vector2 force, int playerId, bool impulse)
    {

        if (playerId != _playerId.PlayerNumber.Value) return;
        Debug.Log("push player");
        Debug.Log(force);
        if (impulse)
        _playerComponents.playerRigidbody.AddForce(force,ForceMode2D.Impulse);
        else
        {
            _playerComponents.playerRigidbody.AddForce(force, ForceMode2D.Force);
        }
    }
    public void MovePlayer(Vector3 position, int playerId)
    {
        MovePlayerServerRpc(position, playerId);
     
    }
    [ServerRpc(RequireOwnership =false)]
    private void MovePlayerServerRpc(Vector3 position, int playerId)
    {
        MovePlayerClientRpc(position, playerId);
    }
    [ClientRpc]
    private void MovePlayerClientRpc(Vector3 position, int playerId)
    {
        if (playerId != _playerId.PlayerNumber.Value) return;
        transform.position = position;
    }
}
