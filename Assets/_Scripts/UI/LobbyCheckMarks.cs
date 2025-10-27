using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LobbyCheckMarks : MonoBehaviour
{

   
    private void OnEnable()
    {
        LobbySettings.TeamBattle = false;
        LobbySettings.RandomLevels = false;
        LobbySettings.RandomAbilityEachRound = false;
    }
    public void OnTeamValueChanged(bool newValue)
    {
        LobbySettings.TeamBattle = newValue;
    }

    public void OnRandomAbilityValueChanged(bool newValue)
    {
        LobbySettings.RandomAbilityEachRound = newValue;
    }
    public void OnRandomMapsValueChanged(bool newValue)
    {
        LobbySettings.RandomLevels = newValue;
    }
}
