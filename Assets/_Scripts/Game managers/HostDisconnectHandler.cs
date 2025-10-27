using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HostDisconnectHandler : MonoBehaviour
{

    private float checkInterval = 2f; // Interval for periodic checks
    private float lastCheckTime = 0f;
    private bool isHostDisconnected = false;

    private void Start()
    {
        if (NetworkManager.Singleton != null)
        {
            // Register for the OnClientDisconnectCallback to handle disconnection events.
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnect;
        }
    }

    private void Update()
    {
        // Periodically check the connection status
        if (Time.time - lastCheckTime >= checkInterval && !isHostDisconnected)
        {
            lastCheckTime = Time.time;
            CheckHostConnection();
        }
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            // Unregister the callback to prevent memory leaks.
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnect;
        }
    }

    private void OnClientDisconnect(ulong clientId)
    {
        // Log the disconnection for debugging.
        Debug.Log($"Client disconnected: {clientId}");

        // If the local client is no longer connected, assume the host is gone.
        if (!NetworkManager.Singleton.IsConnectedClient && !isHostDisconnected)
        {
            HandleHostDisconnection();
        }
    }

    private void CheckHostConnection()
    {
        // Check if the client is still connected to the host.
        if (NetworkManager.Singleton != null && !NetworkManager.Singleton.IsConnectedClient && !isHostDisconnected)
        {
            Debug.Log("Detected host disconnection during periodic check.");
            HandleHostDisconnection();
        }
    }

    private void HandleHostDisconnection()
    {
        isHostDisconnected = true; // Prevent redundant calls
        Debug.Log("Host has disconnected. Returning to the fallback scene...");

        // Shut down the NetworkManager to clean up resources.
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.Shutdown();
        }
        isHostDisconnected = false;
        Cursor.visible = true;
        // Load a fallback scene (e.g., Main Menu or SampleScene).
        SceneManager.LoadScene("MainMenu");
    }
}
