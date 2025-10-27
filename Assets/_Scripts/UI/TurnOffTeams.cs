using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class TurnOffTeams : NetworkBehaviour
{

    [SerializeField] private GameObject _TeamObject;
    private void Start()
    {
        if (!IsServer) return;
        if (LobbySettings.TeamBattle == false)
        {
            TurnOffMenuClientRpc();
            NetworkManager.OnClientConnectedCallback += OnPlayerJoined;
        }

      
    }

    private void OnDisable()
    {
        if (LobbySettings.TeamBattle == false)
            NetworkManager.OnClientConnectedCallback -= OnPlayerJoined;
    }
    private void OnPlayerJoined(ulong id)
    {
        TurnOffMenuClientRpc();
    }
    [ClientRpc]
    private void TurnOffMenuClientRpc()
    {
        _TeamObject.SetActive(false);
    }
}
