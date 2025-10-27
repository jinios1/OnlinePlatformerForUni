using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName = "KnockbackAbilitySO", menuName = "Abilities/Knockback Ability")]
public class KnockbackAbilitySO : AbilityAbstractSO
{
    [SerializeField] private int damage =3;
    [SerializeField] private float knockbackForce = 5f; // я не знаю как ты хочешь вводить расход ресурсов в игре и какие там будут расстояния так что пока так потом балансить будем хех
    [SerializeField] private float abilityRange = 3f;
    [SerializeField] private string _animationName="punch";
    [SerializeField] private Vector3 _punchOffset;
    [SerializeField] private LayerMask _playerLayers;
    [SerializeField] private GameObject _effectPrefab;
    public override void UseNormalAbility(PlayerComponentsManager playerComponentsManager)
    {
        float direction = 1;
        if (playerComponentsManager.transform.rotation.eulerAngles.y != 0)
        {
            direction *= -1;
        }
        Collider2D[] hits = Physics2D.OverlapCircleAll(playerComponentsManager.transform.position+direction*_punchOffset, abilityRange,_playerLayers);
        
        // я решил пока такую тычку сделать надо ли так хз если что просто удалишь или под себя изменишь
        OnlineSpawner.instance.SpawnObject(_effectPrefab, playerComponentsManager.transform.position + direction * _punchOffset,Vector3.zero);
        playerComponentsManager.animator.Play(_animationName);
        foreach (var hit in hits)
        {
            if (hit.gameObject != playerComponentsManager.gameObject)
            { 
                HealthScript targetHealth = hit.GetComponent<HealthScript>();
                if (targetHealth != null)
                {
                    targetHealth.GetKnockDown(0.1f);
                    targetHealth.TakeDamage(damage, targetHealth.GetComponent<PlayerId>().PlayerNumber.Value); // тригерим получение урона с твоим скриптом
                }

                Rigidbody2D targetRigidbody = hit.GetComponent<Rigidbody2D>();
                if (targetRigidbody != null)
                {

                    Vector2 knockbackDirection = (hit.transform.position - playerComponentsManager.transform.position).normalized; // куда летим
                    targetRigidbody.GetComponent<PlayerComponentsManager>().PlayerPhysics.AddForce(knockbackDirection * knockbackForce, targetHealth.GetComponent<PlayerId>().PlayerNumber.Value,true);
                }

                Debug.Log($"{hit.gameObject.name} получил {damage} урона и был оттолкнут."); // обажаю добавлять дебаг
            }
        }
    }

    public override void UseSpecialAbility(PlayerComponentsManager playerComponentsManager)
    {
        return;
    }
} // тут всё +- банально много коментов нету смысла оставлять но мб всё хуйня если что удалишь как и в прошлый раз
