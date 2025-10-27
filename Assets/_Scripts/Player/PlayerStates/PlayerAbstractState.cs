using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerAbstractState : BaseStateAbstract<PlayerStatesManager.PlayerStates>
{
    protected PlayerComponentsManager _componentsManager;

    protected PlayerStatesManager _StatesManager;

    public enum StateType
    {
        normal,
        air,
        special
    }
    [field: SerializeField] public StateType stateType { get; private set; }
    private void Awake()
    {
        _componentsManager = GetComponent<PlayerComponentsManager>();

        _StatesManager = GetComponent<PlayerStatesManager>();
    }
    protected IEnumerator FallDelay()
    {
        yield return new WaitForSeconds(_componentsManager.PlayerStats.DropDelay);
        if (CheckBottomCollision() == false && _StatesManager.GetStateType() == StateType.normal)
        {
            _StatesManager.SwitchState(PlayerStatesManager.PlayerStates.air);
        }
    }
    public bool CheckBottomCollision()
    {
       return (Physics2D.OverlapBox((Vector2)transform.position + _componentsManager.PlayerStats.collisionForGroundCheckOffset, _componentsManager.PlayerStats.collisionForGroundBoxSize, 0, _componentsManager.PlayerStats.collisionForGroundCheckLayers)) ;
    }
    private void OnValidate()
    {
        _componentsManager = GetComponent<PlayerComponentsManager>();

        _StatesManager = GetComponent<PlayerStatesManager>();
    }
    private void OnDrawGizmos()
    {
      
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireCube((Vector2)transform.position + _componentsManager.PlayerStats.collisionForGroundCheckOffset, _componentsManager.PlayerStats.collisionForGroundBoxSize);
    }
}
