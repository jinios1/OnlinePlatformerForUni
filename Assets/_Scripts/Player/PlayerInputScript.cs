using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputScript : MonoBehaviour
{
   
   
    public PlayerInput playerInput { get; private set; }

    public InputAction Jump { get; private set; }


    public InputAction Walk { get; private set; }

    public InputAction Attack { get; private set; }

    public InputAction UltimateAttack { get; private set; }

    public InputAction Pause { get; private set; }
   
    public InputAction Interact { get; private set; }

    void Awake()
    {

        playerInput = GetComponent<PlayerInput>();

     
        Jump = playerInput.actions["Jump"];

        Walk = playerInput.actions["Walk"];

        Interact = playerInput.actions["Interact"];

        Attack = playerInput.actions["Attack"];

        UltimateAttack = playerInput.actions["UltimateAttack"];

        Pause = playerInput.actions["Pause"];

    
    }
    private void Start()
    {

        if (NetworkManager.Singleton.LocalClientId == gameObject.GetComponent<NetworkObject>().OwnerClientId)
            playerInput.enabled = true;
    }
    public void GetInputActionChanged()
    {

    }
    public Vector2 GetMousePosition()
    {
      return  playerInput.actions["MousePos"].ReadValue<Vector2>();
    }
    public Vector2 GetControllerAim()
    {
        return playerInput.actions["controllerAim"].ReadValue<Vector2>();
    }
    public bool IsMouse()
    {
        if (playerInput.actions["controllerAim"].ReadValue<Vector2>() == Vector2.zero)
        {
           // if (playerInput.currentControlScheme == "controller") { return fals}
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool IsMouseUsed()
    {
        if (playerInput.currentControlScheme == "keyboard")
        {
            return true;
        }
        else
            return false;
    }


}
