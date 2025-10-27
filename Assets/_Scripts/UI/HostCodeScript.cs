using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HostCodeScript : MonoBehaviour
{
    private TextMeshProUGUI _codeText;
    void Start()
    {
        _codeText = GetComponent<TextMeshProUGUI>();
     _codeText.text=OnlineController.instance.GetJoinCode();
    }

   
}
