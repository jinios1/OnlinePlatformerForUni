using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerId : NetworkBehaviour
{

    public NetworkVariable<int> PlayerNumber { get; private set; } =new NetworkVariable<int>( 0);

    public NetworkVariable<int> teamNumber { get; private set; }=new NetworkVariable<int>( 0);

    public enum Team
    {
        red,
        blue,
        green,
        purple
    }

    public event Action<int> UpdateTeamNumber;
    public event Action<int> UpdateNumber;
    private void Start()
    {
        Debug.Log($"player number={PlayerNumber.Value}  teamNumber={teamNumber.Value}");
    }
    public void SetPlayerId( int number)
    {
        PlayerNumber.Value = number;

        UpdateNumber?.Invoke(number);
    }
    public void SetPlayerTeam( int number)
    {
        teamNumber.Value = number;
        UpdateTeamNumber?.Invoke(number);
    }

}
