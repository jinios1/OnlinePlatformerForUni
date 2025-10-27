using Cinemachine;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;

public class PlayersCenter : MonoBehaviour
{
   private List<Transform> _players= new List<Transform>();
    private CinemachineBrain cinemachineBrain;
    [SerializeField] private float _SoftZoneOffset = 2f;
    [SerializeField] private float _deadzoneOffset = 4f;
    [SerializeField] private float _offsetDivider = 2f;
    private void Start()
    {
        cinemachineBrain = Camera.main.GetComponent<CinemachineBrain>();
        AddPlayerToList(0);
    }
    private void OnEnable()
    {
        GameFlowManager.instance.PlayerSpawned += AddPlayerToList;
        NetworkManager.Singleton.OnClientDisconnectCallback += AddPlayerToList;
    }
   
    private void AddPlayerToList(ulong id)
    {
        _players.Clear();
        foreach (var player in GameFlowManager.instance._players)
        {
            _players.Add(player.transform);
        }
    }
    private void OnDisable()
    {
        GameFlowManager.instance.PlayerSpawned -= AddPlayerToList;
        NetworkManager.Singleton.OnClientDisconnectCallback -= AddPlayerToList;
    }
    private void Update()
    {
        if (_players.Count > 0)
        {

            float totalX = 0f;
            float totalY = 0f;
            foreach (var player in _players)
            {
                if (player == null) continue;
                totalX += player.position.x;
                totalY += player.position.y;
            }
            float centerX = totalX / _players.Count;
            centerX = math.clamp(centerX, cinemachineBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.position.x - _deadzoneOffset, cinemachineBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.position.x + _deadzoneOffset);

            float centerY = totalY / _players.Count;
            float offset =  cinemachineBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.position.x - centerX;
            if (math.abs(offset) >= _SoftZoneOffset)
            {
          
              transform.position = new Vector3(centerX, cinemachineBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.position.y, 0f);
            }
            else
            {
                transform.position = new Vector3(cinemachineBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.position.x, cinemachineBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.position.y, 0f);
            }
        }
        
    }
}
