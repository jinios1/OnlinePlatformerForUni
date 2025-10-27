using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class PlayerDeathState : PlayerAbstractState
{
    [SerializeField] private GameObject[] toTurnOff;
    public override void EnterState()
    {
        if (IsOwner)
        {
            EnterDeathStateServerRpc();
        }
    }
    [ServerRpc]
    private void EnterDeathStateServerRpc()
    {
        foreach (var t in toTurnOff) 
        { 
        t.SetActive(false);
        }
        EnterDeathStateClientRpc();
    }
    [ClientRpc]
    private void EnterDeathStateClientRpc()
    {
        if (!IsServer)
        {
            foreach (var t in toTurnOff)
            {
                t.SetActive(false);
            }
        }
    }
    public override void ExitState()
    {
        if (IsOwner)
            ExitDeathStateServerRpc();
        return;
    }
    [ServerRpc]
    private void ExitDeathStateServerRpc()
    {
        foreach (var t in toTurnOff)
        {
            t.SetActive(true);
        }
        ExitDeathStateClientRpc();
    }
    [ClientRpc]
    private void ExitDeathStateClientRpc()
    {
        foreach (var t in toTurnOff)
        {
            t.SetActive(true);
        }
    }
    public override void FixedUpdateState()
    {
        return;
    }

    public override void UpdateState()
    {
        return;
    }

}
