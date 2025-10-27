using UnityEngine;

public class DamageBlock : MonoBehaviour
{
    [SerializeField] private int _damage;
    [SerializeField] private float _knockDownTime;
    [SerializeField] private float _knockback;
    [SerializeField] private LayerMask _playerLayer;
    private void Damage(HealthScript healthScript, Vector2 relativeDirection)
    {
      
        healthScript.TakeDamage(_damage, healthScript.GetComponent<PlayerId>().PlayerNumber.Value);
        if (_knockDownTime > 0)
        {
            healthScript.GetKnockDown(_knockDownTime);
        }
        healthScript.GetComponent<PhysicsInteractions>().SetVelocity(_knockback * relativeDirection.normalized, healthScript.GetComponent<PlayerId>().PlayerNumber.Value);
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((_playerLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            Damage(collision.GetComponent<HealthScript>(), ((Vector2)collision.transform.position - collision.ClosestPoint(collision.transform.position).normalized)+Vector2.up);
        }
    }

}
