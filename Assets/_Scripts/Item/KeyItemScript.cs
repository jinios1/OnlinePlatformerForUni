using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public class KeyItemScript : NetworkBehaviour
{

    public static KeyItemScript instance;
    private int _CapturerTeam;

    [field:SerializeField] public float _PointsToCapture { get; private set; } =100;

    private float _pointsCaptured;

    [SerializeField] private float _TimeBetweenPoints;

    private float _timerForPoints;


    private List<(int, int)> _teamMembersCapturing=new List<(int,int)>();

    public event Action<int, float> OnTeamStoppedCapturing;
    public event Action<int,float> OnTeamCapturing;

    public event Action<int> OnItemCaptured;

    [SerializeField] private LayerMask _playerMask;

    public event Action<KeyItemScript, KeyItemScript> OnItemChanged;

    [SerializeField] private AudioClip _capturingSound;
    [SerializeField] private AudioClip _capturedSound;
    private void OnEnable()
    {
       
        if (instance != null&&instance.gameObject!=this.gameObject)
        {
            instance?.OnItemChanged(this,instance);
            instance.gameObject.SetActive(false);
        }
            instance = this;
        
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    { if (!IsOwner) return;
        if ((_playerMask.value & (1 << collision.gameObject.layer)) > 0)
        {
            PlayerId id=collision.gameObject.GetComponent<PlayerId>();

            _teamMembersCapturing.Add((id.teamNumber.Value, id.PlayerNumber.Value));
            if (_CapturerTeam != id.teamNumber.Value)
            {
                _pointsCaptured = 0;
                _CapturerTeam = id.teamNumber.Value;
            }
            _timerForPoints = (float)NetworkManager.ServerTime.Time;

            PlaySoundEnterServerRpc();
         
        }
    }
    private bool CheckIfOneTeam()
    {
        bool oneTeam = true;

        if (_teamMembersCapturing.Count == 0) return false;
        int firstTeam = _teamMembersCapturing[0].Item1;
        foreach(var team in _teamMembersCapturing)
        {
            if (team.Item1 != firstTeam)
            {
                oneTeam = false;
            }
        }
        _CapturerTeam = firstTeam;
        return oneTeam;
    }
    private void Update()
    {
        if (!IsOwner) return;
        
       
        if (CheckIfOneTeam())
        {
            


            if (NetworkManager.ServerTime.Time - _timerForPoints >= _TimeBetweenPoints)
            {
                _pointsCaptured++;
                _timerForPoints = (float)NetworkManager.ServerTime.Time;

            }



            OnTeamCapturing?.Invoke(_CapturerTeam, _pointsCaptured);
            OnTeamCapturingClientRpc(_CapturerTeam, _pointsCaptured);
            if (_pointsCaptured >= _PointsToCapture)
            {
                _pointsCaptured = 0;
                OnTeamCapturing?.Invoke(_CapturerTeam, _pointsCaptured);
                OnTeamCapturingClientRpc(_CapturerTeam, _pointsCaptured);
                _teamMembersCapturing.Clear();
                OnItemCaptured?.Invoke(_CapturerTeam);
                OnItemCapturedClientRpc(_CapturerTeam);
                PlaySoundCaputredServerRpc();
            }
        }
    }
    [ClientRpc]
    private void OnTeamCapturingClientRpc(int team, float points)
    {
        if (IsServer) return;
        OnTeamCapturing?.Invoke(team, points);
    }
    [ClientRpc]
    private void OnItemCapturedClientRpc(int team)
    {
        if (IsServer) return;
        OnItemCaptured?.Invoke(team);
    }
    [ServerRpc]
 private void PlaySoundEnterServerRpc()
    {
        PlayEnterSoundClientRpc();
    }
    [ServerRpc]
    private void PlaySoundCaputredServerRpc()
    {
        playCapturedSoundClientRpc();
    }
    [ClientRpc]
    private void PlayEnterSoundClientRpc()
    {
        AudioManager.audioManager.PlaySound(_capturingSound);
    }
    [ClientRpc]
    private void playCapturedSoundClientRpc()
    {
        AudioManager.audioManager.PlaySound(_capturedSound);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsOwner) return;

        if ((_playerMask.value & (1 << collision.gameObject.layer)) > 0)
        {
         PlayerId id=   collision.gameObject.GetComponent<PlayerId>();
            _teamMembersCapturing.Remove((id.teamNumber.Value, id.PlayerNumber.Value));
           
            if (_teamMembersCapturing.Exists(i => i.Item1 == _CapturerTeam))
            {
                return;
            }

            OnTeamStoppedCapturing?.Invoke(_CapturerTeam, _pointsCaptured);
                 //   OnTeamCapturing?.Invoke(_CapturerTeam, _pointsCaptured);
                
          
           
           

        }
    }
}
