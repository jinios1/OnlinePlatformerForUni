using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Accessibility;
using UnityEngine.VFX;

public class Lightning : NetworkBehaviour
{
    [SerializeField] private float _timeTillGoal;

     private Vector3 _lastPosition;
    private Vector3 _StartingPosition;
    private VisualEffect _lightingEffect;
    private float _timer;
    private EdgeCollider2D _collider;
    private void Awake()
    {
        _lightingEffect = GetComponent<VisualEffect>();
        _collider = GetComponent<EdgeCollider2D>();
    }
    public void SetUpLightning(Vector3 lastPosition)
    {
        _lastPosition = lastPosition;
        _StartingPosition = transform.position;
    }

    private void Update()
    {
        if (IsServer)
        {

            _timer += Time.deltaTime;

            Vector3 currentPosition = Vector3.Lerp(_StartingPosition, _lastPosition, _timer / _timeTillGoal);

            _lightingEffect.SetVector3("bottom position", _lightingEffect.transform.InverseTransformPoint( currentPosition));
           
            List<Vector2> points = new List<Vector2>();
            points.Add(_StartingPosition);
            points.Add(currentPosition);
            _collider.SetPoints(points);
            UpdateVisualsClientRpc(currentPosition,_StartingPosition);
        }
    }

    [ClientRpc]
    private void UpdateVisualsClientRpc(Vector3 newPosition, Vector3 startingPos)
    {
        if (_lightingEffect != null && _collider != null)
        {
            _lightingEffect.SetVector3("bottom position", _lightingEffect.transform.InverseTransformPoint(newPosition));
            List<Vector2> points = new List<Vector2>();
            points.Add(transform.InverseTransformPoint(startingPos));
            points.Add(transform.InverseTransformPoint(newPosition));
            _collider.SetPoints(points);
        }
    }
}
