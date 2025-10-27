using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Users;

public class PlayerSpawner : NetworkBehaviour
{
    private List<Transform> _RemainingSpawns = new List<Transform>();

    public static PlayerSpawner instance;
  private PlayerInputManager _playerInputManager;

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
    private void Start()
    {

      foreach(var item in LevelManager.Instance.currentLevel._playerSpawnPositions)
        {
            _RemainingSpawns.Add(item);
        }
        _playerInputManager = FindFirstObjectByType<PlayerInputManager>();

        if (OnlineController.instance.GetOnlineMode())
        {
            _playerInputManager.enabled = false;
       
            SpawnPlayer();
        }
      
    }
    private void OnEnable()
    {
        if (!OnlineController.instance.GetOnlineMode())
        {
            ++InputUser.listenForUnpairedDeviceActivity;
            InputUser.onUnpairedDeviceUsed += OnInputEvent;
        }
    
    }
    private void OnDisable()
    {

        if (!OnlineController.instance.GetOnlineMode())
        {
            --InputUser.listenForUnpairedDeviceActivity;
            InputUser.onUnpairedDeviceUsed -= OnInputEvent;
        }

     
    }

   
    private void OnInputEvent(InputControl control,InputEventPtr eventPtr)
    {
         SpawnPlayer();
    }
    private void SpawnPlayer(ulong id)
    {
        SpawnPlayer();
    }
    private void SpawnPlayer(PlayerInput input)
    {
        
        SpawnPlayer();
    }
  
    private void SpawnPlayer()
    {
      
        //    _RemainingSpawns.Remove(chosenPosition);

        OnlineSpawner.instance.SpawnPlayerObject();

    }
    
}
