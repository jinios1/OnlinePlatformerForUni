using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseInput : NetworkBehaviour
{
    private PlayerInputScript inputScript;

    private void Awake()
    {
        inputScript = GetComponent<PlayerInputScript>();
    }

    private void Start()
    {
        if (!IsOwner) return;
        inputScript.Pause.performed += PauseGame;

        
        Cursor.visible = false;
    }

    private void PauseGame(InputAction.CallbackContext context)
    {
        GameObject.FindGameObjectWithTag("PauseMenu").GetComponent<PauseMenuScript>().Pause();
    }
    private void OnDisable()
    {
        if (IsOwner)
            inputScript.Pause.performed -= PauseGame;
    }
}
