using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class PlayerWinsCounter : NetworkBehaviour
{
    [SerializeField] private int _teamNumber;

    private ulong playerId;
    [SerializeField] private GameObject _CounterObject;

    [SerializeField] private TextMeshProUGUI _counterText;

    private int _winsAmount;
    private void Start()
    {
        if (IsServer)
        {
            if (LobbySettings.TeamBattle)
            {
                ToggleCounterOn(0);
            }
            else
            {
               

                NetworkManager.Singleton.OnClientDisconnectCallback += ToggleCounterOff;
            }
            GameFlowManager.instance.PlayerSpawned += ToggleCounterOn;
            KeyItemScript.instance.OnItemCaptured += AddWin;

            KeyItemScript.instance.OnItemChanged += OnSwitchedLevels;

        


           
        }

    }

    private void AddWin(int id)
    {
        if (id == _teamNumber)

        {

            _winsAmount++;

            _counterText.text = _winsAmount.ToString();

            AddWinClientRpc(id, _winsAmount);
        }

    }
    [ClientRpc]
    private void AddWinClientRpc(int id, int wins)
    {
        if (id == _teamNumber)

        {

            _counterText.text = wins.ToString();

        }
    }


    private void OnSwitchedLevels(KeyItemScript previous, KeyItemScript current)
    {
        previous.OnItemCaptured += AddWin;
        current.OnItemCaptured -= AddWin;
        previous.OnItemChanged += OnSwitchedLevels;
        current.OnItemChanged -= OnSwitchedLevels;
    }
    private void ToggleCounterOn(ulong id)
    {
        if (LobbySettings.TeamBattle==false)
            if (GameFlowManager.instance._players.Find(i => i.OwnerClientId == id).GetComponent<PlayerId>().PlayerNumber.Value == _teamNumber)

            {
                playerId = id;
                _CounterObject.SetActive(true);

                _counterText.text = _winsAmount.ToString();
                ToggleCounterOnClientRpc(id);
                AddWinClientRpc(GameFlowManager.instance._players.Find(i => i.OwnerClientId == id).GetComponent<PlayerId>().PlayerNumber.Value, _winsAmount);
            }
        if (LobbySettings.TeamBattle)
        {
            _CounterObject.SetActive(true);

            _counterText.text = _winsAmount.ToString();
            ToggleCounterOnClientRpc(id);
            AddWinClientRpc(_teamNumber, _winsAmount);
        }

    }
    [ClientRpc]
    private void ToggleCounterOnClientRpc(ulong id)
    {
        StartCoroutine(LateToggleOn(id));
        /*  if (GameFlowManager.instance._players.Find(i => i.OwnerClientId == id).GetComponent<PlayerId>().PlayerNumber.Value == playerNumber)

          {
              playerId = id;
              _CounterObject.SetActive(true);

          }*/
    }
    private IEnumerator LateToggleOn(ulong id)
    {
        yield return new WaitUntil(() => GameFlowManager.instance._players.Find(i => i.OwnerClientId == NetworkManager.Singleton.LocalClientId) != null);
        if (!LobbySettings.TeamBattle) 
        if (GameFlowManager.instance._players.Find(i => i.OwnerClientId == id).GetComponent<PlayerId>().PlayerNumber.Value == _teamNumber)

        {
            playerId = id;
            _CounterObject.SetActive(true);

        }
        if (!LobbySettings.TeamBattle)
        {
            _CounterObject.SetActive(true);
        }
    }
    private void ToggleCounterOff(ulong id)
    {
        if (id == playerId)

        {
            _CounterObject.SetActive(false);
            ToggleCounterOffClientRpc(id);
        }
    }
    [ClientRpc]
    private void ToggleCounterOffClientRpc(ulong id)
    {
        if (id == playerId)

        {
            _CounterObject.SetActive(false);
        }
    }

}
