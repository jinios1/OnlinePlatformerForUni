using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class DestroyObjectScript : NetworkBehaviour
{
    [SerializeField] private float _timerBeforeDeleted;
    void Start()
    {
        if (!IsServer) return;
        StartCoroutine(delete());
    }

   private IEnumerator delete()
    {
        yield return new WaitForSeconds(_timerBeforeDeleted);
       
        DestroyServerRpc();
        StopCoroutine(delete());
    }
    [ServerRpc(RequireOwnership =false)]
    private void DestroyServerRpc()
    {
        NetworkObject.Despawn(true);

     //   DestroyClientRpc();
        
    }
    [ClientRpc]
    private void DestroyClientRpc()
    {
        if (IsOwner)
            NetworkManager.Destroy(gameObject);
    }
}
