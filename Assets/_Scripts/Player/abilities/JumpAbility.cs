using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName ="Jump ability",menuName ="Abilities/Jump ability")]
public class JumpAbility : AbilityAbstractSO
{
    [SerializeField] private float _force = 40f;
    public override void UseNormalAbility(PlayerComponentsManager playerComponentsManager)
    {
        playerComponentsManager.PlayerPhysics.AddForce(_force * Vector2.up, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value, true);
    }

    public override void UseSpecialAbility(PlayerComponentsManager playerComponentsManager)
    {
       foreach(var player in GameFlowManager.instance._players)
        {
          player.GetComponent<PhysicsInteractions>().AddForce(_force * Vector2.up, player.PlayerNumber.Value, true);
        }
    }
}
