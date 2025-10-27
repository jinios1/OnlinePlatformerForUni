using System.Collections.Generic;
using UnityEngine;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using Unity.Services.Authentication;
using Unity.Services.Core;
using System.Threading.Tasks;
using Unity.Netcode.Transports.UTP;
using Unity.Netcode;
using Unity.Networking.Transport.Relay;
using UnityEngine.SceneManagement;


public class LobbyManager : MonoBehaviour
{
    public static LobbyManager Instance;
    public Lobby CurrentLobby { get; private set; }
    public string JoinCode { get; private set; }

    private async void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }

        await UnityServices.InitializeAsync();

        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }


    public async Task<List<Lobby>> GetLobbiesAsync()
    {
        QueryResponse response = await Lobbies.Instance.QueryLobbiesAsync();
        return response.Results;
    }

    public async Task CreateLobbyAsync(string lobbyName, int maxPlayers, bool isPrivate)
    {
        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxPlayers - 1);
        JoinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

        CreateLobbyOptions options = new CreateLobbyOptions
        {
            IsPrivate = isPrivate,
            Data = new Dictionary<string, DataObject> {
                { "joinCode", new DataObject(DataObject.VisibilityOptions.Member, JoinCode) }
            }
        };

        CurrentLobby = await Lobbies.Instance.CreateLobbyAsync(lobbyName, maxPlayers, options);
        RelayServerData relayServerData = new RelayServerData(allocation, "dtls");

        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);
     
        OnlineController.instance.SetJoinCode(JoinCode);
        OnlineController.instance.SetOnline(true);
    NetworkManager.Singleton.StartHost();
      NetworkManager.Singleton.SceneManager.LoadScene("SampleScene", LoadSceneMode.Single);
    }

    public async Task JoinLobbyAsync(Lobby lobby)
    {
        CurrentLobby = await Lobbies.Instance.JoinLobbyByIdAsync(lobby.Id);
        string joinCode = CurrentLobby.Data["joinCode"].Value;

        JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
        RelayServerData relayServerData = new RelayServerData(joinAllocation, "dtls");

        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);
     NetworkManager.Singleton.StartClient();
       OnlineController.instance.SetOnline(true);
  
    }

    public async Task JoinLobbyByCodeAsync(string code)
    {
        JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(code);

        RelayServerData relayServerData = new RelayServerData(joinAllocation, "dtls");

        NetworkManager.Singleton.GetComponent<UnityTransport>().SetRelayServerData(relayServerData);
        OnlineController.instance.SetOnline(true);
       NetworkManager.Singleton.StartClient();

        // No need to join Lobby service if using direct join code for Relay
        // You may skip tracking lobby here or add additional custom logic
    }

    public async void LeaveLobby()
    {
        if (CurrentLobby != null)
        {
            await Lobbies.Instance.RemovePlayerAsync(CurrentLobby.Id, AuthenticationService.Instance.PlayerId);
            CurrentLobby = null;
        }
    }
}
