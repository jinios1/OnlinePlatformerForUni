using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

[CreateAssetMenu(fileName = "Swap ability", menuName = "Abilities/Swap ability")]
public class SwapAbility : AbilityAbstractSO
{
    [SerializeField] private LayerMask _playerLayer;

    [SerializeField] private NetworkObject _swapEffect;

    [SerializeField] private int _damage=5;
    public override void UseNormalAbility(PlayerComponentsManager playerComponentsManager)
    {
        Collider2D otherPlayer = Physics2D.OverlapCircle(playerComponentsManager.playerCursor.GetAimPosition(), 1f, _playerLayer);
        
        if (otherPlayer != null)
        {
            if (otherPlayer.GetComponent<PlayerId>().PlayerNumber.Value == playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value) return;
            Vector3 selfPosition = playerComponentsManager.transform.position;
            Instantiate(_swapEffect, selfPosition, Quaternion.identity).Spawn(true);
            Instantiate(_swapEffect, otherPlayer.transform.position, Quaternion.identity).Spawn(true);
            playerComponentsManager.PlayerPhysics.MovePlayer(otherPlayer.transform.position, playerComponentsManager.GetComponent<PlayerId>().PlayerNumber.Value);
            otherPlayer.GetComponent<HealthScript>().TakeDamage(_damage,otherPlayer.GetComponent<PlayerId>().teamNumber.Value);
            otherPlayer.GetComponent<PhysicsInteractions>().MovePlayer(selfPosition, otherPlayer.GetComponent<PlayerId>().PlayerNumber.Value);
        }
    }

    public override void UseSpecialAbility(PlayerComponentsManager playerComponentsManager)
    {

        Vector3[] originalPositions = new Vector3[GameFlowManager.instance._players.Count];
        for (int i = 0; i < GameFlowManager.instance._players.Count; i++)
        {
            originalPositions[i] = GameFlowManager.instance._players[i].transform.position;
        }

       
        for (int i = originalPositions.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
        
            Vector3 temp = originalPositions[i];
            originalPositions[i] = originalPositions[randomIndex];
            originalPositions[randomIndex] = temp;
        }

  
        for (int i = 0; i < GameFlowManager.instance._players.Count; i++)
        {
            var player = GameFlowManager.instance._players[i];
            var physicsInteractions = player.GetComponent<PhysicsInteractions>();

            if (player.GetComponent<PlayerId>().teamNumber.Value!=playerComponentsManager.GetComponent<PlayerId>().teamNumber.Value)
            player.GetComponent<HealthScript>().TakeDamage(_damage,player.GetComponent<PlayerId>().teamNumber.Value);

            if (physicsInteractions != null)
            {
               
                Instantiate(_swapEffect, originalPositions[i], Quaternion.identity).Spawn(true);
                physicsInteractions.MovePlayer(originalPositions[i], player.PlayerNumber.Value);
            }
            else
            {
                Debug.LogWarning($"Player {player.name} is missing a PhysicsInteractions component!");
            }
        }
    }
}
