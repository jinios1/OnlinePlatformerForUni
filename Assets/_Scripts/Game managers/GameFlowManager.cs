using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;


public class GameFlowManager : NetworkBehaviour
{
 

    public static GameFlowManager instance;

    
    public List<PlayerId> _players { get; private set; } = new List<PlayerId>();

    
    private void Awake()
    {
 
            instance = this;


    }
    public event Action<ulong> PlayerSpawned;
    private void Start()
    {
      
       
        if (!IsServer) return;
        AddPlayer(null);
        OnlineSpawner.instance.OnPlayerSpawned += AddPlayer;
        NetworkManager.OnClientDisconnectCallback += UnsubscribeFromDeadPlayers;
        NetworkManager.OnClientDisconnectCallback += RemovePlayer;

    }
    private void OnDisable()
    {

       
        if (!IsServer) return;
        OnlineSpawner.instance.OnPlayerSpawned -= AddPlayer;
        NetworkManager.OnClientDisconnectCallback -= UnsubscribeFromDeadPlayers;
        NetworkManager.OnClientDisconnectCallback -= RemovePlayer;
    }
    public void SetUpTeamForPlayer(ulong player, int team)
    {
        SetUpTeamServerRpc(player, team);
    }
    [ServerRpc(RequireOwnership =false)] 
    private void SetUpTeamServerRpc(ulong player, int team)
    {
        if (LobbySettings.TeamBattle)
        _players.Find(i=>i.OwnerClientId == player).teamNumber.Value=team;
    }
    
    private void AddPlayer(NetworkObject player)
    {
        Debug.Log("added player");
     GameObject[] players=   GameObject.FindGameObjectsWithTag("Player");
        _players.Clear();
        for (int i = 0; i < players.Length; i++)
        {
            _players.Add(players[i].GetComponent<PlayerId>());
            Debug.Log(_players[i].PlayerNumber.Value);
            players[i].GetComponent<PlayerId>().SetPlayerId( i);

            if (!LobbySettings.TeamBattle) 
            {
                players[i].GetComponent<PlayerId>().SetPlayerTeam(i);
            }
         
          
         
        }
        foreach(var item in _players)
        {
            PlayerSpawned?.Invoke(item.OwnerClientId);
        }
        SetPlayersClientRpc();
    }
    private void RemovePlayer(ulong id)
    {
        _players.Remove(_players.Find(i => i.OwnerClientId == id));
        RemovePlayerClientRpc(id);
    }
    [ClientRpc]
    private void RemovePlayerClientRpc(ulong id)
    {if (IsServer) return;
        _players.Remove(_players.Find(i => i.OwnerClientId == id));
    }
    [ClientRpc]
    private void SetPlayersClientRpc()
    {
        if (IsServer) return;
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        _players.Clear();
        for (int i = 0; i < players.Length; i++) {
            _players.Add(players[i].GetComponent<PlayerId>());
          
         
        }
        foreach (var item in _players)
        {
            PlayerSpawned?.Invoke(item.OwnerClientId);
        }

       
    }
 
    private void UnsubscribeFromDeadPlayers(ulong id)
    {
        _players.Find(i => i.OwnerClientId == id).GetComponent<HealthScript>().OnDied -= RespawnPlayer;
    }
    public void RespawnPlayer(NetworkObject player)
    {
        LevelManager.Instance.currentLevel.MovePlayer(player);
    }
}
