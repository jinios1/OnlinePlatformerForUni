using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GrowShrinkCircle : NetworkBehaviour
{
    [SerializeField] private float _growSizePercent = 3f;

    [SerializeField] private float _timeGrowing = 2f;
    [SerializeField] private float _timeShrinking = 0.5f;
    [SerializeField] private float _timeStay = 1f;
    private bool _growing=true;



    private Vector3 _startScale;
 
    private void Start()
    {
       if (IsOwner)
        {
            StartCoroutineServerRpc();
        }
    }
    [ServerRpc]
   private void StartCoroutineServerRpc()
    {
     _startScale=transform.localScale;
        transform.localScale = Vector3.zero;
        StartCoroutine(UpdateSize());
    }

    private IEnumerator UpdateSize()
    {
        

      for (double timer=0;timer<=_timeGrowing;timer+=NetworkManager.ServerTime.FixedDeltaTime)
        {
            
            Vector3 size = Vector3.Lerp(Vector3.zero, _startScale * _growSizePercent,(float) (( timer)/_timeGrowing));

            transform.localScale = size;

            yield return null;

        }
        double time = NetworkManager.ServerTime.Time;
        yield return new WaitUntil(() => NetworkManager.ServerTime.Time - time >= _timeStay);
        for (double timer = 0; timer <= _timeShrinking; timer += NetworkManager.ServerTime.FixedDeltaTime)
        {

            Vector3 size = Vector3.Lerp(_startScale * _growSizePercent, Vector3.zero,  (float)((timer) / _timeShrinking));
            transform.localScale = size;

            yield return null;

        }
        NetworkObject.Despawn(true);
    }

   
}
