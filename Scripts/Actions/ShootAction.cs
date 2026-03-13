using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootAction : BaseAction
{
    private int maxShootDistance = 7;
    public event EventHandler OnShoot;
    [SerializeField] private LayerMask obstacleLayerMask;

    private enum State
    {
        Aiming,
        Shooting,
        Cooloff,
    }
    private State state;
    private float stateTimer;

    private bool canshootArrow;

    private Unit targetUnit;
    public override string GetActionName()
    {
        return "Shoot";
    }
    private void Update()
    {
        if (!isActive)
        {
            return;
        }
        switch (state)
        {
            case State.Aiming:
                float rotateSpeed = 10f;
                Vector3 aimDir = targetUnit.GetWorldPosition() - unit.GetWorldPosition();
                transform.forward = Vector3.Slerp(transform.forward, aimDir, Time.deltaTime*rotateSpeed);
                break;
            case State.Shooting:
                if (canshootArrow)
                {
                    Shoot();
                    canshootArrow = false;
                }
                return;
            case State.Cooloff:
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
            case State.Aiming:
                state = State.Shooting;
                break;
            case State.Shooting:
                break;
            case State.Cooloff:
                ActionComplete();
                break;
        }
    }

    private void Shoot()
    {
        OnShoot?.Invoke(this, EventArgs.Empty);
    }


    public override List<GridPosition> GetValidActionGridPositionList()
    {
        GridPosition unitGridPosition = unit.Unit_GetGridPosition();
        return GetValidActionGridPositionList(unitGridPosition);
    }
    public List<GridPosition> GetValidActionGridPositionList(GridPosition unitGridPosition)
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();

        for (int x = -maxShootDistance; x <= maxShootDistance; x++)
        {
            for (int z = -maxShootDistance; z <= maxShootDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;
                if (!LevelGrid.Instance.LG_IsValidGridPosition(testGridPosition))
                {
                    continue;
                }
                int testDistance = Mathf.Abs(x) + Mathf.Abs(z);
                if (testDistance > maxShootDistance)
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
                float unitShoulderHeight = 2f;
                Vector3 unitWorldPosition = LevelGrid.Instance.LG_GetWorldPosition(unitGridPosition);
                Vector3 shootOrigin = unitWorldPosition + Vector3.up * unitShoulderHeight;
                Vector3 targetPoint = testUnit.GetWorldPosition() + Vector3.up * unitShoulderHeight;
                Vector3 shootDir = (targetPoint - shootOrigin).normalized;
                float shootDistance = Vector3.Distance(shootOrigin, targetPoint) + 0.1f;
                Vector3 boxSize = new Vector3(0.2f, 0.5f, 0.01f);
                if(Physics.BoxCast(
                        shootOrigin, 
                        boxSize,                                              
                        shootDir,
                        Quaternion.identity,
                        shootDistance,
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
        state = State.Aiming;
        float aimingStateTime = .5f;
        stateTimer = aimingStateTime;
        canshootArrow = true;
        ActionStart(onActionComplete);
    }
    public void OnArrowHit()
    {
        state = State.Cooloff;
        float CooloffStateTime = 0.2f;
        stateTimer = CooloffStateTime;
    }
    public Unit GetTargetUnit()
    {
        return targetUnit;
    }
    public int GetMaxShootDistance()
    {
        return maxShootDistance;
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        Unit testUnit = LevelGrid.Instance.GetSingleUnitAtGridPosition(gridPosition);
        if (testUnit == null) return null;
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = 100 + Mathf.RoundToInt((1 - testUnit.GetHealthNormalized()) * 100f),
        };
    }

    public int GetTargetCountAtPosition(GridPosition gridPosition)
    {
        return GetValidActionGridPositionList(gridPosition).Count;
    }
}
