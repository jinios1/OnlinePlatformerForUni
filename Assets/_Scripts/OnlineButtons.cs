using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
public class OnlineButtons : MonoBehaviour
{


   [SerializeField] private TextMeshProUGUI text;

  [SerializeField]  private TextMeshProUGUI inputField;

    [SerializeField] private NetworkObject player;
        private bool hosted=false;

    private async void Awake()
    {
        await UnityServices.InitializeAsync();

        await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }
    public void ServerSet()
    {
        NetworkManager.Singleton.StartServer();
    }
    public async void StartClient()
    {
        
        try
        {
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(inputField.text.Substring(0,6));
           
            RelayServerData relayServerData = new RelayServerData(joinAllocation, "dtls");
           
            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);

            NetworkManager.Singleton.StartClient();
      
        }
        catch(RelayServiceException e)
        {
            Debug.Log(e);
        }
      
    }
   
    public async void StartClient(string code)
    {
      
        try
        {
   
            JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(code);

            RelayServerData relayServerData = new RelayServerData(joinAllocation, "dtls");

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);


            NetworkManager.Singleton.StartClient();

        
        }
        catch (RelayServiceException e)
        {
            Debug.Log(e);
        }

    }
  
    public void StartSinglePlayer()
    {
        if (hosted) return;
        hosted = true;
        NetworkManager.Singleton.StartHost();
      

    }
    public async void StartHost()
    {
        if (hosted) return;
        hosted = true;
        try
        {
          
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(3);

            string code = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

            text.text = code;

            RelayServerData relayServerData = new RelayServerData(allocation, "dtls");

            NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);


          
            NetworkManager.Singleton.StartHost();
      

           


        }
        catch (RelayServiceException e)
        {
            hosted = false;
            Debug.Log(e);
        }

    }
}
