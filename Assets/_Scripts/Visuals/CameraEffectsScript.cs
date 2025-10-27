using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;


public class CameraEffectsScript : NetworkBehaviour
{
    private CinemachineBrain _cameraBrain;

    public static CameraEffectsScript instance;

 //   [SerializeField] private Transform PlayerCenter;
 //   private List<Transform> _players=new List<Transform>();
    private void Awake()
    {
        _cameraBrain = Camera.main.GetComponent<CinemachineBrain>();

   //   PlayerCenter=  GameObject.FindGameObjectWithTag("Center").transform;
    }


    /* private void Update()
     {
         int left=0, right=0;
         for (int i = 0; i < _players.Count; i++) 
         { 
         if (_players[i].position.x < _cameraBrain.transform.position.x-2f)
             {
                 left++;
             }
             else if (_players[i].position.x > _cameraBrain.transform.position.x + 2f)
             {

             }
         }
     }*/

  /*  private void Update()
    {
        _cameraBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.LookAt(new Vector3(PlayerCenter.position.x, _cameraBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.position.y, _cameraBrain.ActiveVirtualCamera.VirtualCameraGameObject.transform.position.z));
    }*/
    private void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            if (IsOwner)
            DespawnServerRpc();
        }
    }
 
    [ServerRpc]
    public void DespawnServerRpc()
    {
        NetworkObject.Despawn(true);
    }
    public void ShakeCameraForSeconds(int amplitude, int frequency, float time)
    {
       if (!IsServer)
        {
            ShakeCameraServerRpc(amplitude, frequency, time);
        }
        else
        {
            StartCoroutine(ShakeCameraIe(amplitude, frequency, time));
        }
        Debug.Log("shake camera");
    }

   private void SetCameraShake(int amplitude, int frequency)
    {
        CinemachineBasicMultiChannelPerlin perlin = _cameraBrain.ActiveVirtualCamera.VirtualCameraGameObject.GetComponentInChildren<CinemachineBasicMultiChannelPerlin>();
        
        perlin.m_AmplitudeGain = amplitude;
        perlin.m_FrequencyGain = frequency;
    }

    [ServerRpc(RequireOwnership =false)]
   public void ShakeCameraServerRpc(int amplitude, int frequency, float time)
    {
        StartCoroutine(ShakeCameraIe(amplitude, frequency, time));
    }
    private IEnumerator ShakeCameraIe(int amp, int freq, float time)
    {
        double currentTime = NetworkManager.ServerTime.Time;
       
     
        SetCameraShake(amp, freq);
        ShakeCameraClientRpc(amp, freq);
        Debug.Log("shake camera ie");
        while (NetworkManager.ServerTime.Time - currentTime < time)
        {
            yield return null;
        }
        SetCameraShake(0,0);
        ShakeCameraClientRpc(0, 0);
    }

    [ClientRpc]
    public void  ShakeCameraClientRpc(int amplitude, int frequency)
    {if (!IsServer)
        SetCameraShake(amplitude, frequency);
    }
}
