using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class KeyItemVisuals : NetworkBehaviour
{

    [SerializeField] private Slider _slider;
    [SerializeField] private TextMeshProUGUI _playerId;

    [SerializeField] private TextSO _capturingText;

    [SerializeField] private TextSO _capturedText;
    [SerializeField] private TextSO _leftText;
    private void OnDisable()
    {
        if (!IsServer) return;
        KeyItemScript.instance.OnItemCaptured -= ChangeTextToPlayerCaptured;
        KeyItemScript.instance.OnTeamCapturing -= ChangeSliderAndText;
        KeyItemScript.instance.OnItemChanged -= OnChangedInstance;
        KeyItemScript.instance.OnTeamStoppedCapturing -= ChangeSliderAndTextStoppedCapture;
    }
    private void Start()
    {
        if (!IsServer) return;
        KeyItemScript.instance.OnItemCaptured += ChangeTextToPlayerCaptured;
        KeyItemScript.instance.OnTeamCapturing += ChangeSliderAndText;
        KeyItemScript.instance.OnItemChanged += OnChangedInstance;
        KeyItemScript.instance.OnTeamStoppedCapturing += ChangeSliderAndTextStoppedCapture;
    }
    private void ChangeSliderAndTextStoppedCapture(int id, float value)
    {
        _playerId.text = _leftText.GetText();
        _playerId.text = _playerId.text.Replace(_leftText.ReplaceWithValue, id.ToString());
        _slider.value = value / KeyItemScript.instance._PointsToCapture;
        ChangeSliderAndTextStoppedCaptureClientRpc(id, value);  
    }
    [ClientRpc]
    private void ChangeSliderAndTextStoppedCaptureClientRpc(int id, float value)
    {
        _playerId.text = _leftText.GetText();
        _playerId.text = _playerId.text.Replace(_leftText.ReplaceWithValue, id.ToString());
        _slider.value = value / KeyItemScript.instance._PointsToCapture;
    }
    private void ChangeSliderAndText( int id,float value)
    {
       
            _playerId.text = _capturingText.GetText();
            _playerId.text = _playerId.text.Replace(_capturingText.ReplaceWithValue, id.ToString());

        
        _slider.value = value/KeyItemScript.instance._PointsToCapture;
        ChangeSliderAndTextClientRpc(id, value);
    }
    [ClientRpc]
    private void ChangeSliderAndTextClientRpc(int id, float value)
    {
        
        
            _playerId.text = _capturingText.GetText();
            _playerId.text = _playerId.text.Replace(_capturingText.ReplaceWithValue, id.ToString());

        
        _slider.value = value / KeyItemScript.instance._PointsToCapture;
    }
    private void ChangeTextToPlayerCaptured(int id)
    {
        _playerId.text = _capturedText.GetText();
        _playerId.text = _playerId.text.Replace(_capturingText.ReplaceWithValue, id.ToString());
        ChangeTextToPlayerCapturedClientRpc(id);
    }
    [ClientRpc]
    private void ChangeTextToPlayerCapturedClientRpc(int id)
    {
        _playerId.text = _capturedText.GetText();
        _playerId.text = _playerId.text.Replace(_capturingText.ReplaceWithValue, id.ToString());
    }
    private void OnChangedInstance(KeyItemScript itemScript, KeyItemScript previousItem)
    {
      //  if (!IsServer) return;
        if (previousItem != null) { 
        previousItem.OnItemCaptured -= ChangeTextToPlayerCaptured;
        previousItem.OnTeamCapturing -= ChangeSliderAndText;
        previousItem.OnItemChanged -= OnChangedInstance;
            previousItem.OnTeamStoppedCapturing -= ChangeSliderAndTextStoppedCapture;
            }
        itemScript.OnItemChanged += OnChangedInstance;
        itemScript.OnItemCaptured += ChangeTextToPlayerCaptured;
        itemScript.OnTeamCapturing += ChangeSliderAndText;
        itemScript.OnTeamStoppedCapturing += ChangeSliderAndTextStoppedCapture;
    }
}
