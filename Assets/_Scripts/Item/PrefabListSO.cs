using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="prefab List",menuName ="Scriptable objects/prefab list")]
public class PrefabListSO : ScriptableObject
{
    [field: SerializeField] public List<GameObject> prefabs { get; private set; }
}
