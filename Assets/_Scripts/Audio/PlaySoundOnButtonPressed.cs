using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlaySoundOnButtonPressed : MonoBehaviour
{
    [SerializeField] private AudioClip _pressSound;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }
    private void OnEnable()
    {
        _button.onClick.AddListener(OnPressed);
    }
    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnPressed);
    }
    private void OnPressed()
    {
        AudioManager.audioManager.PlaySound(_pressSound);
    }
}
