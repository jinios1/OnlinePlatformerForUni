using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class TeamButton : MonoBehaviour
{

    [SerializeField] private GameObject _teamMenu;
    [SerializeField] private int team;
    private void Start()
    {
        Cursor.visible = true;
    }
    private void OnDisable()
    {
        Cursor.visible = false;
    }
    public void OnPressed()
    {
        
        _teamMenu.SetActive(false);
        GameFlowManager.instance.SetUpTeamForPlayer(NetworkManager.Singleton.LocalClientId,team);
    }
}
