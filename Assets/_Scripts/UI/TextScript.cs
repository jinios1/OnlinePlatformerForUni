using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextScript : MonoBehaviour
{
    private enum TextType
    {
        normalText,
        value
    }
    [SerializeField] private TextType _type;

    [SerializeField] private TextSO _text;

    private TextMeshProUGUI _textMeshProUGUI;

    private TextMeshPro _textMesh;

   
    private string _valueString="";
    private void Awake()
    {
        TryGetComponent<TextMeshProUGUI>(out _textMeshProUGUI);

        TryGetComponent<TextMeshPro>(out _textMesh);

    }
    private void Start()
    {
        SetText<int>(0);
    }
    private void OnEnable()
    {
        LanguageSettings.ChangeLanguage += UpdateTextLanguage;
    }
    private void OnDisable()
    {
        LanguageSettings.ChangeLanguage -= UpdateTextLanguage;
    }

    public void UpdateTextLanguage(LanguageSettings.Language language)
    {
        SetText<string>(_valueString);
    }
    
    private void SetText()
    {
        if (_textMeshProUGUI != null)
        {
            _textMeshProUGUI.text = _text.GetText();
        }
        else if (_textMesh != null)
        {
            _textMesh.text = _text.GetText();
        }
    }
    public void SetText<T>(T value)
    {
        string text="";
        switch (_type)
        {
            case TextType.normalText:text = _text.GetText(); break;

            case TextType.value: text = _text.GetText().Replace(_text.ReplaceWithValue, value.ToString()); _valueString = value.ToString(); break;

        }
        if (_textMeshProUGUI != null)
        {
            _textMeshProUGUI.text = text;
        }
       else if (_textMesh != null)
        {
            _textMesh.text = text;
        }
    }
    public void SetText(string text)
    {
        _textMeshProUGUI.text = text;
    }
}
