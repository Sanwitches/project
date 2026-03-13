using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBallAction : BaseAction
{
    private int maxThrowDistance = 6;
    public event EventHandler OnThrow;
    [SerializeField] private LayerMask obstacleLayerMask;
    private enum State
    {
        Aiming,
        Throwing,
        Cooloff,
    }
    private State state;
    private float stateTimer;
    private Vector3 targetPosition;

    private bool canThrowFireBall;

    public override string GetActionName()
    {
        return "FireBall";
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
                Vector3 ThrowDir = targetPosition - unit.GetWorldPosition();
                transform.forward = Vector3.Slerp(transform.forward, ThrowDir, Time.deltaTime*rotateSpeed);
                break;
            case State.Throwing:
                if (canThrowFireBall)
                {
                    Throw();
                    canThrowFireBall = false;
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
                state = State.Throwing;
                break;
            case State.Throwing:
                break;
            case State.Cooloff:
                ActionComplete();
                break;
        }
    }

    private void Throw()
    {
        OnThrow?.Invoke(this, EventArgs.Empty);
    }


    public override List<GridPosition> GetValidActionGridPositionList()
    {
        GridPosition unitGridPosition = unit.Unit_GetGridPosition();
        return GetValidActionGridPositionList(unitGridPosition);
    }
    public List<GridPosition> GetValidActionGridPositionList(GridPosition unitGridPosition)
    {
        List<GridPosition> validGridPositionList = new List<GridPosition>();

        for (int x = -maxThrowDistance; x <= maxThrowDistance; x++)
        {
            for (int z = -maxThrowDistance; z <= maxThrowDistance; z++)
            {
                GridPosition offsetGridPosition = new GridPosition(x, z);
                GridPosition testGridPosition = unitGridPosition + offsetGridPosition;
                if (!LevelGrid.Instance.LG_IsValidGridPosition(testGridPosition))
                {
                    continue;
                }
                int testDistance = Mathf.Abs(x) + Mathf.Abs(z);
                if (testDistance > maxThrowDistance)
                {
                    continue;
                }
                Vector3 testPosition = LevelGrid.Instance.LG_GetWorldPosition(testGridPosition);
                float unitShoulderHeight = 2f;
                Vector3 unitWorldPosition = LevelGrid.Instance.LG_GetWorldPosition(unitGridPosition);
                Vector3 shootOrigin = unitWorldPosition + Vector3.up * unitShoulderHeight;
                Vector3 shootDir = (testPosition - shootOrigin).normalized;
                float shootDistance = Vector3.Distance(shootOrigin, testPosition) + 0.1f;
                Vector3 boxSize = new Vector3(0.2f, 0.5f, 0.01f);
                if(Physics.BoxCast(
                        shootOrigin, 
                        boxSize,                                              
                        shootDir,
                        Quaternion.LookRotation(shootDir),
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
        targetPosition = LevelGrid.Instance.LG_GetWorldPosition(gridPosition);
        state = State.Aiming;
        float aimingStateTime = .5f;
        stateTimer = aimingStateTime;
        canThrowFireBall = true;
        ActionStart(onActionComplete);
    }

    public void OnFireBallHit()
    {
        state = State.Cooloff;
        float CooloffStateTime = 0.2f;
        stateTimer = CooloffStateTime;
    }
    public Vector3 GetTargetPosition()
    {
        return targetPosition;
    }
    public int GetMaxThrowDistance()
    {
        return maxThrowDistance;
    }

    public override EnemyAIAction GetEnemyAIAction(GridPosition gridPosition)
    {
        Vector3 targetWorldPosition = LevelGrid.Instance.LG_GetWorldPosition(gridPosition);
        float damageRadius = 4f; 
        Collider[] colliderArray = Physics.OverlapSphere(targetWorldPosition, damageRadius);
        int targetCount = 0;
        foreach (Collider collider in colliderArray)
        {
            if (collider.TryGetComponent<Unit>(out Unit targetUnit))
            {
                if (targetUnit.IsEnemy() != unit.IsEnemy())
                {
                    targetCount++;
                }
                if (targetUnit.IsEnemy() == unit.IsEnemy())
                {
                    targetCount--;
                }
            }
        }
        if (targetCount <= 0)
        {
            return null;
        }
        return new EnemyAIAction
        {
            gridPosition = gridPosition,
            actionValue = 50 + targetCount * 15, 
        };
    }

}
