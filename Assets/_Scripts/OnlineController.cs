using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class OnlineController : MonoBehaviour
{
    private string _JoinCode;

    public static OnlineController instance;

    private bool _Online;

   
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }
      
    }
    public bool GetOnlineMode()
    {
        return _Online;
    }
    public void SetOnline(bool online)
    {
        _Online = online;
    }
    public void SetJoinCode(string code)
    {
        _JoinCode = code;
    }
    public string GetJoinCode()
    {
        return _JoinCode;
    }
    
}
