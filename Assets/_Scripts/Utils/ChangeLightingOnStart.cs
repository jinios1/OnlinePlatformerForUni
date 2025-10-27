using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class ChangeLightingOnStart : NetworkBehaviour
{

    [SerializeField] private Color _color;
    [SerializeField] private float _transitionTime=1;
    [SerializeField] private float _ShakeCameraTime = 5f;
    void Start()
    {
     
        GlobalLightingController.Instance.SetNewColor(_color, _transitionTime);
      
        CameraEffectsScript.instance.ShakeCameraForSeconds(3, 3, _ShakeCameraTime);

    }

    public override void OnDestroy()
    {
        base.OnDestroy();
        if (!IsServer) return;

        GlobalLightingController.Instance.SetInitialColor(_transitionTime);
    }
}
