using UnityEngine;
using Unity.Netcode;

public class MovingPlatform : NetworkBehaviour
{
    [SerializeField] private Vector2 offsetsXY = new Vector2(-5f, 5f);

    [SerializeField] private float speed;

    private Vector3 startPosition;

    private float direction = 1f;


  
    private void Start()
    {
        if (!IsServer) return;

        startPosition = transform.position;
    
    }

    private void Update()
    {
        if (!IsServer) return;
        MovePlatform();
    }

    private void MovePlatform()
    {

        transform.position =transform.position+ ((Vector3)offsetsXY.normalized) * NetworkManager.ServerTime.FixedDeltaTime * speed*direction;
        
     
    }
}
