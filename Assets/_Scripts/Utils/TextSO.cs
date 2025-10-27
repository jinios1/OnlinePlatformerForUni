using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName ="Text SO", menuName ="Scriptable objects/Text SO")]
public class TextSO : ScriptableObject
{
    [SerializeField] private string _textRU;

    [SerializeField] private string _textEng;

   [field:SerializeField] public string ReplaceWithValue { get; private set; }
    public string GetTextRu()
    {
        return _textRU;
    }
    public string GetTextEng()
    {
        return _textEng;
    }

    public string GetText()
    {
        string text= GetTextRu();
       switch (LanguageSettings.gameLanguage)
        {
            case LanguageSettings.Language.Rus: text= GetTextRu(); break;
            case LanguageSettings.Language.Eng:text= GetTextEng(); break;
        }
        return text;
    }
    public string GetText(LanguageSettings.Language language)
    {
        string text = GetTextRu();

        switch (language)
        {
            case LanguageSettings.Language.Rus: text = GetTextRu(); break;
            case LanguageSettings.Language.Eng: text = GetTextEng(); break;
        }
        return text;
    }
}
