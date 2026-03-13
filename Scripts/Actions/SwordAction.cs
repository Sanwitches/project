using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class SwordAction : BaseAction
{
    private int maxAttackDistance = 1;
    public event EventHandler OnSwordAttack;
    [SerializeField] private LayerMask obstacleLayerMask;
    [SerializeField] private GameObject swordTrailGameObject;
    public static event EventHandler onAnySwordHit;
    private enum State
    {
        BeforeSwordHit,
        AfterSwordHit,
        CompletedWait
    }
    private State state;
    private float stateTimer;
    private Unit targetUnit;

    private void Start()
    {
        swordTrailGameObject.SetActive(false);
    }
    public override string GetActionName()
    {
        return "Sword";
    }
    private void Update()
    {
        if (!isActive)
        {
            return;
        }
        switch (state)
        {
            case State.BeforeSwordHit:
                float rotateSpeed = 10f;
                Vector3 targetDir = targetUnit.GetWorldPosition() - unit.GetWorldPosition();
                transform.forward = Vector3.Slerp(transform.forward, targetDir, Time.deltaTime*rotateSpeed);
                break;
            case State.AfterSwordHit:
                break;
            case State.CompletedWait:
                break;
        }
        stateTimer -= Time.deltaTime;
        if(stateTimer <= 0f)
        {
            NextState(); 
        }
    }

    private void NextState()
    {
        switch (state)
        {
            case State.BeforeSwordHit:
                state = State.AfterSwordHit;
                float afterHitStateTime = 0.3f;
                stateTimer = afterHitStateTime;
                swordTrailGameObject.SetActive(true);
                break;
            case State.AfterSwordHit:
                onAnySwordHit.Invoke(this, EventArgs.Empty);
                targetUnit.Damage(100);
                swordTrailGameObject.SetActive(false);
                state = State.CompletedWait;
                stateTimer = 1.5f;
                break;
            case State.CompletedWait:
                ActionComplete();
                break;
        }
    }

    public override List<GridPosition> GetValidActionGridPositionList()
    {
        GridPosition unitGridPosition = unit.Unit_GetGridPosition();
        return GetValidActionGridPositionList(unitGridPosition);
    }
    public List<GridPosition> GetValidActionGridPositionList(GridPosition unitGridPosition)
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();

        for (int x = -maxAttackDistance; x <= maxAttackDistance; x++)
        {
            for (int z = -maxAttackDistance; z <= maxAttackDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;
                if (!LevelGrid.Instance.LG_IsValidGridPosition(testGridPosition))
                {
                    continue;
                }
                if (!LevelGrid.Instance.HasAnyUnitOnGridPosition(testGridPosition))
                {
                    continue; 
                }
                Unit testUnit = LevelGrid.Instance.GetSingleUnitAtGridPosition(testGridPosition);
                if (testUnit.IsEnemy() == unit.IsEnemy())
                {
                    continue; 
                }
                Vector3 testPosition = LevelGrid.Instance.LG_GetWorldPosition(testGridPosition);
                float unitShoulderHeight = 1.5f;
                Vector3 unitWorldPosition = LevelGrid.Instance.LG_GetWorldPosition(unitGridPosition);


                Vector3 startPos = unitWorldPosition + Vector3.up * unitShoulderHeight;
                Vector3 endPos = testPosition + Vector3.up * unitShoulderHeight;

                Vector3 AttackDir = (endPos - startPos).normalized;
                float AttackDistance = Vector3.Distance(startPos, endPos);
                Vector3 boxSize = new Vector3(0.25f, 0.4f, 0.1f);
                if(Physics.BoxCast(
                        startPos, 
                        boxSize,                                              
                        AttackDir,
                        Quaternion.LookRotation(AttackDir),
                        AttackDistance,
                        obstacleLayerMask))
                {
                    continue;
                }                            
                validGridPositionList.Add(testGridPosition);
            }
        }
        return validGridPositionList;
    }

    public override void TakeAction(GridPosition gridPosition, Action onActionComplete)
    {
        targetUnit = LevelGrid.Instance.GetSingleUnitAtGridPosition(gridPosition);
        state = State.BeforeSwordHit;
        float beforeHitStateTime = 0.3f;
        stateTimer = beforeHitStateTime;
        OnSwordAttack?.Invoke(this, EventArgs.Empty);
        ActionStart(onActionComplete);
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        Unit targetUnit = LevelGrid.Instance.GetSingleUnitAtGridPosition(gridPosition);
        if (targetUnit == null) return null;
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = 0,
        };
    }
    public int GetMaxAttackDistance()
    {
        return maxAttackDistance;
    }
    public Unit GetTargetUnit()
    {
        return targetUnit;
    }
}
