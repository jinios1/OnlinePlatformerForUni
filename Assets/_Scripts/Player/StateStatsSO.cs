using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="State stats",menuName ="Scriptable objects/State stats")]
public class StateStatsSO : ScriptableObject
{
    [field: SerializeField] public float walkSpeed { get; private set; }

    [field: SerializeField] public float accelerationLerp { get; private set; }

    [field: SerializeField] public float jumpForce { get; private set; }

    [field: SerializeField] public float jumpHold { get; private set; }

    [field: SerializeField] public float timeInJump { get; private set; }

    [field: SerializeField] public float airSpeed { get; private set; }

    [field:SerializeField] public float DropDelay { get; private set; }
    [field: SerializeField] public float normalGravity { get; private set; }

    [field: SerializeField] public float downGravity { get; private set; }

    [field: SerializeField] public float Mass { get; private set; }

    [field: SerializeField] public float Drag { get; private set; }

    [field: SerializeField] public Vector2 collisionForGroundBoxSize { get; private set; }

    [field: SerializeField] public Vector2 collisionForGroundCheckOffset { get; private set; }

    [field: SerializeField] public LayerMask collisionForGroundCheckLayers { get; private set; }

    [field:SerializeField] public LayerMask triggerCheckLayers { get; private set; }
}
