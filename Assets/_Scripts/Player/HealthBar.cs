using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
  [SerializeField]  private HealthScript _healthScript;

    private Transform _HealthBarVisual;

    [SerializeField] private SpriteRenderer _HealthBarRenderer;
    [SerializeField] private SpriteRenderer _TeamRenderer;
    private float _initialSizeX;

    [SerializeField] private Color[] _healthColorsForEachPlayer = new Color[4];

    [SerializeField] private Color[] _teamColor=new Color[4];
    private void Awake()
    {
        _HealthBarVisual = transform.GetChild(0);
        _initialSizeX = _HealthBarVisual.localScale.x;
      
    }
    private void OnEnable()
    {
        _healthScript.OnDamageTaken += ChangeBarSize;
        _healthScript.OnHealed += ChangeBarSize;
        GetComponentInParent<PlayerId>().teamNumber.OnValueChanged += UpdateTeam;

    }

    private void Start()
    {

        StartCoroutine(LateStart());
    }
    private void UpdateTeam(int oldValue, int newValue)
    {
        _TeamRenderer.color = _teamColor[GetComponentInParent<PlayerId>().teamNumber.Value % _teamColor.Length];
    }

    private IEnumerator LateStart()
    {
        yield return new WaitUntil(() => GameFlowManager.instance._players.Find(i => i.OwnerClientId == NetworkManager.Singleton.LocalClientId) != null);
        _HealthBarRenderer.color = _healthColorsForEachPlayer[GetComponentInParent<PlayerId>().PlayerNumber.Value % _healthColorsForEachPlayer.Length];
        _TeamRenderer.color = _teamColor[GetComponentInParent<PlayerId>().teamNumber.Value % _teamColor.Length];
        
    }
 
    private void OnDisable()
    {
        _healthScript.OnDamageTaken -= ChangeBarSize;
        _healthScript.OnHealed -= ChangeBarSize;

    }
    private void ChangeBarSize(int newHp)
    {
        _HealthBarVisual.localScale = new Vector3((float)newHp / (float)_healthScript.maxHealth * _initialSizeX, _HealthBarVisual.localScale.y, 1);
    }
}
