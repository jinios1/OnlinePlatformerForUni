using System.Collections;
using System.Collections.Generic;
using Unity.Netcode.Transports.UTP;
using Unity.Netcode;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay.Models;
using Unity.Services.Relay;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject JoinGameMenu;

    [SerializeField] private GameObject NormalGameMenu;

    [SerializeField] private TextMeshProUGUI _CodeInputField;

    [SerializeField] private string _SceneToLoad;

    private bool _hosted = false;
    private async void Awake()
    {
        await UnityServices.InitializeAsync();

        await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }
    public void SetJoinMenu()
    {
        JoinGameMenu.SetActive(true);
        NormalGameMenu.SetActive(false);
    }
    public void SetNormalMenu()
    {
        JoinGameMenu.SetActive(false);
        NormalGameMenu.SetActive(true);
    }
    public async void StartClient()
    {
        try
        {
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(_CodeInputField.text.Substring(0, 6));

            RelayServerData relayServerData = new RelayServerData(joinAllocation, "dtls");

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

            NetworkManager.Singleton.StartClient();

            OnlineController.instance.SetOnline(true);
        }
        catch (RelayServiceException e)
        {
            Debug.Log(e);
        }

    }
    public async void StartHost()
    {
        if (_hosted) return;
        try
        {
            _hosted = true;
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(3);

            string code = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            OnlineController.instance.SetJoinCode(code);

            RelayServerData relayServerData = new RelayServerData(allocation, "dtls");

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

            NetworkManager.Singleton.StartHost();
           
            OnlineController.instance.SetOnline(true);
            NetworkManager.Singleton.SceneManager.LoadScene(_SceneToLoad, LoadSceneMode.Single);
        }
        catch (RelayServiceException e)
        {
            _hosted = false;
            Debug.Log(e);
        }

    }
    public void StartSinglePlayer()
    {
        if (_hosted) return;

        NetworkManager.Singleton.StartHost();
        OnlineController.instance.SetOnline(false);
        _hosted = true;
        NetworkManager.Singleton.SceneManager.LoadScene(_SceneToLoad, LoadSceneMode.Single);

    }
   
}
