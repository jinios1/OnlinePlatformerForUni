using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class LanguageSettings 
{
    [Serializable]
    public enum Language
    {
        Rus,
        Eng
    }

    public static Language gameLanguage=Language.Rus;

    public static event Action<Language> ChangeLanguage;

 public static void SetLanguage(Language language)
    {
        gameLanguage = language;

        ChangeLanguage?.Invoke(gameLanguage);
    }
}
