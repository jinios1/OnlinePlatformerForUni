using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class LevelManager : NetworkBehaviour
{
    public LevelBehaviourScript currentLevel;
    [SerializeField] private List<LevelBehaviourScript> _levels = new List<LevelBehaviourScript>();

    public static LevelManager Instance { get; private set; }

    public event Action OnLevelChanged;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    private void Start()
    {
        if (!IsServer)
        GetCurrentLvlServerRpc();
    }
    [ServerRpc(RequireOwnership =false)]
    private void GetCurrentLvlServerRpc(ServerRpcParams serverRpcParams= default)
    {
        SetCurrentLevelClientRpc(_levels.IndexOf(currentLevel));
    }
   
    // Метод для установки текущего уровня
    public void SetCurrentLevel(LevelBehaviourScript newLevel)
    {
    

       
        SetCurrentLevelServerRpc(_levels.IndexOf(newLevel));
    }

    // Метод для установки случайного уровня
    public void SetCurrentLevelRandom()
    {
      
        
        int randomIndex = UnityEngine.Random.Range(0, _levels.Count);
        SetCurrentLevelServerRpc(randomIndex);
    }


    [ServerRpc(RequireOwnership = false)]
    private void SetCurrentLevelServerRpc(int levelIndex)
    {
        if (currentLevel != null)
        {
            currentLevel.gameObject.SetActive(false);
        }
        OnLevelChanged?.Invoke();
        currentLevel = _levels[levelIndex];
        currentLevel.gameObject.SetActive(true);
    
        currentLevel.SpawnObjects();

        SetCurrentLevelClientRpc(levelIndex);
    }

    [ClientRpc]
    private void SetCurrentLevelClientRpc(int levelIndex)
    {
        if (IsServer) return;
        OnLevelChanged?.Invoke();
        if (currentLevel != null)
        {
            currentLevel.gameObject.SetActive(false);
        }

        currentLevel = _levels[levelIndex];
        currentLevel.gameObject.SetActive(true);
    }
}
