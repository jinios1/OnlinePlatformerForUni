using UnityEngine;

public class KeyItemParticleVisuals : MonoBehaviour
{
 [SerializeField]  private ParticleSystem _particleSystem;
    private ParticleSystem.MainModule _particleSystemMain;

    [SerializeField] private CircleCollider2D _captureField;

    [SerializeField] private KeyItemScript _keyItem;

    [SerializeField] private Color[] _teamColors;

    private Color _initColor;
    private void Awake()
    {
       
        _particleSystemMain = _particleSystem.main;
        _initColor = _particleSystem.main.startColor.color;

    }
    private void Start()
    {
      _particleSystemMain.startSize = 2.5f * _captureField.radius;
    }
    private void OnEnable()
    {
        _keyItem.OnTeamCapturing += ChangeColor;
    }
    private void OnDisable()
    {
        _keyItem.OnTeamCapturing -= ChangeColor;
    }
    private void ChangeColor(int teamNumber, float captureT)
    {
        _particleSystemMain.startColor = Color.Lerp(_initColor, _teamColors[teamNumber], captureT/_keyItem._PointsToCapture);
    }
}
