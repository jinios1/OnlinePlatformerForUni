using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Ability list",menuName ="Scriptable objects/Ability list")]
public class AbilityListSO : ScriptableObject
{
    [field: SerializeField] public List<AbilityAbstractSO> abilities { get; private set; }
}
