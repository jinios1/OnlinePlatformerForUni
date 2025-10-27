using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowHideScript : MonoBehaviour
{
    [SerializeField] private GameObject toTurnOff;

    [SerializeField] private GameObject toTurnOn;

    public void OnPressed()
    {
        toTurnOff.SetActive(false);
        toTurnOn.SetActive(true);
    }
}
