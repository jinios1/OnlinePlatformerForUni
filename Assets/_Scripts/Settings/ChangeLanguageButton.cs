using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeLanguageButton : MonoBehaviour
{
  public void OnPressed()
    {
        if (LanguageSettings.gameLanguage==LanguageSettings.Language.Eng)
        LanguageSettings.SetLanguage(LanguageSettings.Language.Rus);
        else
        {
            LanguageSettings.SetLanguage(LanguageSettings.Language.Eng);
        }
    }
}
