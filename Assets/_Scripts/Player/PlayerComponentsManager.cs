using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerComponentsManager : MonoBehaviour
{
    [field: SerializeField] public Rigidbody2D playerRigidbody { get; private set; }

    [field: SerializeField] public Animator animator { get; private set; }

    [field: SerializeField] public PlayerInputScript inputScript { get; private set; }

    [field: SerializeField] public StateStatsSO PlayerStats { get; private set; }

    [HideInInspector] public PhysicsInteractions PlayerPhysics { get; private set; }
    [HideInInspector] public PlayerCursor playerCursor { get; private set; }

    [HideInInspector] public AbilitySlot PlayerAbilitySlot { get; private set; }

    [HideInInspector] public HealthScript PlayerHealth { get; private set; }
    private void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        inputScript = GetComponent<PlayerInputScript>();
        PlayerPhysics = GetComponent<PhysicsInteractions>();
        PlayerAbilitySlot = GetComponent<AbilitySlot>();
        playerCursor = GetComponent<PlayerCursor>();

        PlayerHealth = GetComponent<HealthScript>();
    }


   
}
//