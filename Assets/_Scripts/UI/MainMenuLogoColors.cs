using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuLogoColors : MonoBehaviour
{
   List<Image> letterImages=new List<Image>();

    private MainMenuLogoAnimation _mainMenuLogoAnimation;

    private bool _starting = false;

    private float _timer = 0;
    [SerializeField] private float _colorChangeSpeed = 0.3f;
    [SerializeField] private float _offsetPerValue = 2f;
    [SerializeField] private float _colorOffsetPerLetter=1;
    private void Awake()
    {
        _mainMenuLogoAnimation = GetComponent<MainMenuLogoAnimation>();
    }
    private void OnEnable()
    {
        _mainMenuLogoAnimation.AnimationStarted += StartColorChange;
    }
    private void OnDisable()
    {
        _mainMenuLogoAnimation.AnimationStarted -= StartColorChange;
    }
    void Start()
    {
        letterImages=GetComponentsInChildren<Image>().ToList();
    }
    private void StartColorChange()
    {
        _starting= true; 
    }
    
    void Update()
    {
        if (!_starting) return;

        _timer += Time.deltaTime;

        for (int i = 0; i < letterImages.Count; i++) 
        {
            letterImages[i].color = new Color(math.clamp(math.abs( math.sin(_timer*_colorChangeSpeed+i * _colorOffsetPerLetter)), 0f, 1f), math.clamp(math.abs(math.sin(_timer*_offsetPerValue * _colorChangeSpeed+i * _colorOffsetPerLetter)), 0f, 1f), math.clamp(math.abs(math.sin(_timer*_offsetPerValue*_offsetPerValue * _colorChangeSpeed + i * _colorOffsetPerLetter)), 0f, 01f),1);
        
        }
    }
}
