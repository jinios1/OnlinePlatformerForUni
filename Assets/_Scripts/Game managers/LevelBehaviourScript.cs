using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class LevelBehaviourScript : MonoBehaviour
{

    public List<Transform> _playerSpawnPositions = new List<Transform>();
    public KeyItemScript KeyItem;
    [SerializeField] private LevelBehaviourScript _nextLevel;
    [SerializeField] private ItemSpawner _itemSpawner;
    public void MovePlayer(NetworkObject player)
   {
        player.GetComponent<PhysicsInteractions>().MovePlayer(GetRandomSpawnPosition(), player.GetComponent<PlayerId>().PlayerNumber.Value);
      
    }
    public void MovePlayer(NetworkObject player,int spawnIndex)
    {
        player.GetComponent<PhysicsInteractions>().MovePlayer(_playerSpawnPositions[spawnIndex].position, player.GetComponent<PlayerId>().PlayerNumber.Value);

    }
    public Vector3 GetRandomSpawnPosition()
    {
        return _playerSpawnPositions[UnityEngine.Random.Range(0, _playerSpawnPositions.Count)].position;
    }

    public void SpawnObjects()
    {
        if (!_itemSpawner.NetworkObject.IsSpawned)
        _itemSpawner.NetworkObject.Spawn(true);
        if (!KeyItem.NetworkObject.IsSpawned)
        KeyItem.NetworkObject.Spawn(true);

    }
    private void OnEnable()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        _itemSpawner.gameObject.SetActive(true);

        KeyItem.gameObject.SetActive(true);
        
        for (int i = 0; i < GameFlowManager.instance._players.Count; i++)
        {
            MovePlayer(GameFlowManager.instance._players[i].GetComponent<NetworkObject>(), i);
        }
        KeyItem.OnItemCaptured += EndLevel;
        
        OnlineSpawner.instance.OnPlayerSpawned += OnPlayerJoined;
    }
    private void OnPlayerJoined(NetworkObject player)
    {
        MovePlayer(player);
    }
    private void OnDisable()
    {
      
        if (!NetworkManager.Singleton.IsServer) return;
        _itemSpawner.gameObject.SetActive(false);

        KeyItem.gameObject.SetActive(false);
        OnlineSpawner.instance.OnPlayerSpawned -= OnPlayerJoined;
        KeyItem.OnItemCaptured -= EndLevel;
    }
    private void EndLevel(int team)
    {
        if (LobbySettings.RandomLevels)
        {
            LevelManager.Instance.SetCurrentLevelRandom();
        }
        else
        LevelManager.Instance.SetCurrentLevel(_nextLevel);
    }
}
