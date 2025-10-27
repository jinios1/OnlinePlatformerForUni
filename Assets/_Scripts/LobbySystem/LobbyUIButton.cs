using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyUIButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _lobbyName;
    [SerializeField] private TextMeshProUGUI _LobbyPlayers;

    [SerializeField] private Button _joinButton;

    public void SetUpInstance(string lobbyName, int playerAmount,Action action)
    {
        _lobbyName.text = lobbyName;
        _LobbyPlayers.text = $"{playerAmount}/4";
        _joinButton.onClick.AddListener(()=>action());
    }
   
   
}
