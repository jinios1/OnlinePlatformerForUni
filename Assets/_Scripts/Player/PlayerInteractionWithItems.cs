using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractionWithItems : NetworkBehaviour
{
    [SerializeField] private LayerMask _itemAbilityLayer;

    private bool _canPickUp = false;

    private ItemWithAbility _Item;

    private PlayerComponentsManager _components;
    [SerializeField] private AudioClip _pickUpSound;
    private void Awake()
    {
        _components = GetComponent<PlayerComponentsManager>();
    }

    private void Start()
    {
        if (!IsOwner) return;
        _components.inputScript.Interact.performed += OnTryingToPickUpItem;
    }
    private void OnDisable()
    {
        if (!IsOwner) return;
        _components.inputScript.Interact.performed -= OnTryingToPickUpItem;
    }
    private void OnTryingToPickUpItem(InputAction.CallbackContext context)
    {

        if (!IsOwner) return;
        if (_canPickUp&&_Item!=null)
        {
          _components.PlayerAbilitySlot.UpdateAbility(_Item.GetAbility());
            _Item.Despawn();
            PlaySoundServerRpc();
        }
    }
    [ServerRpc]
 private void PlaySoundServerRpc()
    {
        AudioManager.audioManager.PlaySound(_pickUpSound);
        PlaySoundClientRpc();
    }

    [ClientRpc]
    private void PlaySoundClientRpc()
    {
        if (!IsServer)
            AudioManager.audioManager.PlaySound(_pickUpSound);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsOwner) return;
        if ((_itemAbilityLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
          
            _canPickUp = true;
            _Item = collision.GetComponent<ItemWithAbility>();
            _Item.DisplayInput();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsOwner) return;
        if ((_itemAbilityLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            if (_Item!=null)
                _Item.HideInput();
            if (_Item.gameObject != collision.GetComponent<ItemWithAbility>().gameObject)
            {
             
                _canPickUp = false;
                _Item = null;
            }
        }
    }
}
