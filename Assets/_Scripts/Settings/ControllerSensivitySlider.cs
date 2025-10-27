using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControllerSensivitySlider : MonoBehaviour
{

    private Slider _slider;

    public static event Action ValueChanged;
    private void Awake()
    {
        _slider = GetComponent<Slider>();
        SetSlider();
    }
    private void SetSlider()
    {
       _slider.value=PlayerPrefs.GetFloat("Sensivity", 200);
    }
    public void OnSliderChanged(float value)
    {
        PlayerPrefs.SetFloat("Sensivity", _slider.value);
        PlayerPrefs.Save();
        ValueChanged?.Invoke();
    }
}
