using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;

using UnityEngine;

public class OnlineSpawner : NetworkBehaviour
{
    public static OnlineSpawner instance;

    [SerializeField] private NetworkObject _playerPrefab;

    [SerializeField] private PrefabListSO _prefabs;

    private List<NetworkObject> _spawnedObjects=new List<NetworkObject>();

    public event Action<NetworkObject> OnPlayerSpawned;
    private void Awake()
    {
      
        if (instance == null)
        {
            instance = this;
          
        }
        else
        {
            Destroy(gameObject);
        }
       
    }
  
    public void SpawnObject(GameObject toSpawn,Vector3 position,Vector3 rotationEuler)
    {
   

        SpawnObjectServerRpc(_prefabs.prefabs.IndexOf(toSpawn), position, rotationEuler);
       
    }
    public void SpawnObject(GameObject toSpawn, Vector3 position, Vector3 rotationEuler,ulong id, int playerNum)
    {


        SpawnObjectServerRpc(_prefabs.prefabs.IndexOf(toSpawn), position, rotationEuler,id,playerNum);

    }
   public void SpawnInstantiatedObjectServerOnly(GameObject toSpawn, ulong id)
    {
        if (!IsServer) return;
        toSpawn.GetComponent<NetworkObject>().SpawnWithOwnership(id,true);
    }
 
    [ServerRpc(RequireOwnership = false)]
    private void SpawnObjectServerRpc(int indexToSpawn, Vector3 positionSpawn, Vector3 rotationEuler, ulong id, int playerNum)
    {
        NetworkObject toSpawn = _prefabs.prefabs[indexToSpawn].GetComponent<NetworkObject>();
   
        NetworkObject spawned = Instantiate(toSpawn, positionSpawn,Quaternion.Euler(rotationEuler));
     
       
        spawned.GetComponent<PlayerId>().SetPlayerId(playerNum);
       
        spawned.GetComponent<PlayerId>().SetPlayerTeam(GameFlowManager.instance._players.Find(i => i.PlayerNumber.Value == playerNum).teamNumber.Value);

        spawned.Spawn(true);
        spawned.ChangeOwnership(id);

    }

    [ServerRpc(RequireOwnership =false)]
    private void SpawnObjectServerRpc(int indexToSpawn,Vector3 positionSpawn,Vector3 rotationEuler,ServerRpcParams serverRpcParams=default)
    {
        NetworkManager.SpawnManager.InstantiateAndSpawn(_prefabs.prefabs[indexToSpawn].GetComponent<NetworkObject>(), serverRpcParams.Receive.SenderClientId, position: positionSpawn,rotation:Quaternion.Euler(rotationEuler));
    }
    public void SpawnPlayerObject()
    {   
        SpawnPlayerServerRpc();
    }
    [ServerRpc(RequireOwnership =false)]
    private void SpawnPlayerServerRpc( ServerRpcParams serverRpcParams = default)
    {
        NetworkObject player = Instantiate(_playerPrefab, LevelManager.Instance.currentLevel.GetRandomSpawnPosition(), Quaternion.identity);
        player.SpawnAsPlayerObject(serverRpcParams.Receive.SenderClientId);
        OnPlayerSpawned?.Invoke(player);
    }

  
}
