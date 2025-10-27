using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;
using Unity.Services.Lobbies.Models;

public class LobbyUIManager : MonoBehaviour
{
    [Header("TextSO References")]
   
  
    public TextSO statusCreatingTextSO;
    public TextSO statusCreatedTextSO;
    public TextSO statusJoiningTextSO;
    public TextSO statusJoinedTextSO;
    public TextSO statusJoinCodeInvalidTextSO;

    [Header("UI Elements")]
    public TMP_InputField lobbyNameInput;
    public TMP_InputField joinCodeInput;
    public TMP_Text statusText;
    public Button createLobbyButton;
    public Toggle privateLobbyToggle;
    public Button refreshButton;
    public Button joinByCodeButton;
    public Transform lobbiesContainer;
    public LobbyUIButton lobbyEntryPrefab;
    public TMP_Text statusHost;
    private async void Start()
    {
        UpdateUIText();
        createLobbyButton.onClick.AddListener(OnCreateLobbyClicked);
        refreshButton.onClick.AddListener(() => _ = UpdateLobbyList());
        joinByCodeButton.onClick.AddListener(OnJoinByCodeClicked);
        await UpdateLobbyList();
    }

    private void UpdateUIText()
    {

        statusText.text = "";
    }

    private async void OnCreateLobbyClicked()
    {
        string lobbyName = lobbyNameInput.text;
        bool isPrivate = privateLobbyToggle.isOn;
        if (lobbyName == "")
        {
            lobbyName = "default lobby";
        }
        statusHost.text = statusCreatingTextSO.GetText();
        await LobbyManager.Instance.CreateLobbyAsync(lobbyName, 4, isPrivate);
        statusHost.text = statusCreatedTextSO.GetText();

    }

    private async void OnJoinByCodeClicked()
    {
        string code = joinCodeInput.text.Trim();

        if (string.IsNullOrEmpty(code))
        {
            statusText.text = statusJoinCodeInvalidTextSO.GetText();
            return;
        }

        statusText.text = statusJoiningTextSO.GetText();

        try
        {
            await LobbyManager.Instance.JoinLobbyByCodeAsync(code);
            statusText.text = statusJoinedTextSO.GetText();
        }
        catch
        {
            statusText.text = statusJoinCodeInvalidTextSO.GetText();
        }
    }

    private async Task UpdateLobbyList()
    {
        foreach (Transform child in lobbiesContainer)
            Destroy(child.gameObject);

        List<Unity.Services.Lobbies.Models.Lobby> lobbies = await LobbyManager.Instance.GetLobbiesAsync();

        foreach (var lobby in lobbies)
        {
            Debug.Log(lobby.Name);
            Debug.Log(lobby.Players.Count);
         LobbyUIButton button=   Instantiate(lobbyEntryPrefab, lobbiesContainer);
            button.SetUpInstance(lobby.Name, lobby.Players.Count,()=>JoinButton(lobby));

          
          
        }
    }
    private async void JoinButton(Lobby lobby)
    {
        
            statusText.text = statusJoiningTextSO.GetText();
            await LobbyManager.Instance.JoinLobbyAsync(lobby);
            statusText.text = statusJoinedTextSO.GetText();
        
    }
}
