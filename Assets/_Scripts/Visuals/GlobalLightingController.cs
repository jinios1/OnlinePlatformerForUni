using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GlobalLightingController : NetworkBehaviour
{
    public static GlobalLightingController Instance;


 

    [SerializeField] private UniversalRendererData _rendererData;
   [SerializeField] private Material _screenColorEffect;

    private bool _effectAnimating = false;

   
    private Color _screenColor;


    private void OnDisable()
    {
        _screenColorEffect.SetColor("_Screen_color", Color.white);
        _screenColorEffect.SetFloat("_MixParameter", 0);
       
    }
    private FullScreenPassRendererFeature FindFullscreenPassFeature(UniversalRendererData data, string name)
    {
        foreach (var feature in data.rendererFeatures)
        {
            if (feature is FullScreenPassRendererFeature passFeature && feature.name == name)
            {
                return passFeature;
            }
        }
        return null;
    }
    private void Start()
    {
        if (IsClient || IsServer)
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                if (IsServer)
                {
                    Destroy(this);
                }
            }
      
        }
        _screenColor= Color.white;
        _screenColorEffect = FindFullscreenPassFeature(_rendererData, "Screen color effects").passMaterial;
        _screenColorEffect.SetFloat("_MixParameter", 0);
    }

    public void SetNewColor(Color color, float transitionSeconds)
    {
        ColorTransitionServerRpc(color, transitionSeconds,false);
    }
    public void SetInitialColor(float transition)
    {
        ColorTransitionServerRpc(_screenColor, transition,true);
    }
    private IEnumerator ColorTransition(Color newColor, float transitionSeconds,bool toZero)
    {


        Color initColor = _screenColorEffect.GetColor("_Screen_color");
        float mix = 0;
        if (toZero)
        {
            mix = 1;
        }
  
        for (float time=0; time <= transitionSeconds; time += Time.deltaTime)
        {
            if (toZero)
            {
                mix = math.lerp(1, 0, time / transitionSeconds);
            }
            else
          mix=math.lerp(0,1,time/transitionSeconds);

            _screenColorEffect.SetColor("_Screen_color", Color.Lerp(initColor,newColor,time/transitionSeconds));
            _screenColorEffect.SetFloat("_MixParameter", mix);
            SetColorClientRpc(Color.Lerp(initColor, newColor, time / transitionSeconds), mix);
            yield return null;
        }
        if (toZero)
        mix = 0;
        else
        {
            mix = 1;
        }
        _screenColorEffect.SetColor("_Screen_color", newColor);
        SetColorClientRpc(newColor, mix);
    }
  
    [ClientRpc]
    private void SetColorClientRpc(Vector4 color,float mix)
    {
        _screenColorEffect.SetColor("_Screen_color", color);
        _screenColorEffect.SetFloat("_MixParameter", mix);

    }
    [ServerRpc(RequireOwnership =false)]
    private void ColorTransitionServerRpc(Vector4 color, float transitionSeconds, bool toZero)
    {
        StartCoroutine(ColorTransition(color,transitionSeconds,toZero));
    }
}
