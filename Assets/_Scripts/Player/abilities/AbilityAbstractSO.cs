using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbilityAbstractSO :ScriptableObject
{
    [field: SerializeField] public Sprite iconNormalAbility { get; private set; }

    [field: SerializeField] public Sprite iconSpecialAbility { get; private set; }

    [field: SerializeField] public Sprite IconMenu { get; private set; }
   
    [field: SerializeField] public float rarity { get; private set; }

    [field: SerializeField] public float CoolDown { get; private set; }

    [field: SerializeField] public int UsesToUltimate { get; private set; }
    [field: SerializeField] public bool HasUltimate { get; private set; } = true;
    public abstract void UseNormalAbility(PlayerComponentsManager playerComponentsManager);

    public abstract void UseSpecialAbility(PlayerComponentsManager playerComponentsManager);
    
}
