using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnitActionSystem : MonoBehaviour
{
    public event EventHandler OnSelectedUnitChanged;
    public event EventHandler OnSelectedActionChanged;
    public event EventHandler OnActionStarted;
    public event EventHandler OnSelectedEnemyChanged;
    public event EventHandler<bool> OnBusychanged;

    public static UnitActionSystem Instance { get; private set; }
    [SerializeField] private Unit selectedUnit;
    [SerializeField] private Unit selectedEnemy;
    [SerializeField] private LayerMask unitLayerMask;

    private BaseAction selectedAction;
    private HealthSystem healthSystem;
    private bool isBusy;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetSelectedUnit(selectedUnit);
        SetSelectedEnemy(selectedEnemy);
        TurnSystem.Instance.OnTurnChanged += TurnSystem_OnTurnChanged;
        Unit.OnAnyUnitDead += Unit_OnAnyUnitDead;
    }

    private void Update()
    {
        if(!TurnSystem.Instance.IsPlayerTurn())
        {
            return;
        }
        if (isBusy)
        {
            return;
        }
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (TryHandleUnitSelection()) return;
        HandleUnitSelection();
    }

    private void HandleUnitSelection()
    {
        if (InputManager.Instance.IsMouseButtonDown_0() && selectedUnit != null)
        {
            GridPosition mouseGridPosition = LevelGrid.Instance.LG_GetGridPosition(MouseWorld.GetPosition());
            if (!selectedAction.IsValidActionGridPosition(mouseGridPosition))
            {
                return;
            }
            if (selectedAction.RequiresSelectedEnemy())
            {
                Unit clickedUnit = LevelGrid.Instance.GetSingleUnitAtGridPosition(mouseGridPosition);
                if (clickedUnit != null && clickedUnit != selectedEnemy)
                {
                    SetSelectedEnemy(clickedUnit);
                    return; 
                }
            }
            if(!selectedUnit.TrySpendActionPointsToTakeAction(selectedAction))
            {
                return;
            }
            SetBusy();
            selectedAction.TakeAction(mouseGridPosition, ClearBusy);
            OnActionStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void SetBusy()
    {
        isBusy = true;
        OnBusychanged?.Invoke(this, isBusy);
    }
    private void ClearBusy()
    {
        isBusy = false;
        OnBusychanged?.Invoke(this, isBusy);
    }

    private bool TryHandleUnitSelection()
    {
        if (InputManager.Instance.IsMouseButtonDown_0())
        {
            Ray ray = Camera.main.ScreenPointToRay(InputManager.Instance.GetMouseScreenPosition());
            if (Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, unitLayerMask))
            {
                if (raycastHit.transform.TryGetComponent<Unit>(out Unit unit))
                {
                    if (unit == selectedUnit)
                    {
                        return false;
                    }
                    if (unit == selectedEnemy)
                    {
                        return false;
                    }
                    if(unit.IsEnemy())
                    {
                        SetSelectedEnemy(unit);
                        return true;
                    }
                    SetSelectedUnit(unit);
                    return true;
                }
            }
        }
        return false;
    }
    private void SetSelectedUnit(Unit unit)
    {
        selectedUnit = unit;
        if (selectedUnit != null)
        {
            SetSelectedAction(selectedUnit.GetAction<MoveAction>());
        }
        else
        {
            SetSelectedAction(null);
        }
        OnSelectedUnitChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetSelectedAction(BaseAction baseAction)
    {
        selectedAction = baseAction;
        OnSelectedActionChanged?.Invoke(this, EventArgs.Empty);
    }

    public Unit GetSelectedUnit()
    {
        return selectedUnit;
    }
    public Unit GetSelectedEnemy()
    {
        return selectedEnemy;
    }

    public BaseAction GetSelectedAction()
    {
        return selectedAction;
    }
    private void SetSelectedEnemy(Unit unit)
    {
        selectedEnemy = unit;
        OnSelectedEnemyChanged?.Invoke(this, EventArgs.Empty);
    }
    private void TurnSystem_OnTurnChanged(object sender, EventArgs e)
    {
        SetSelectedUnit(null);
        SetSelectedEnemy(null); 
    }

    private void Unit_OnAnyUnitDead(object sender, EventArgs e)
    {
        Unit deadUnit = sender as Unit;
        if (deadUnit == selectedUnit)
        {
            SetSelectedUnit(null);
        }
        if (deadUnit == selectedEnemy)
        {
            SetSelectedEnemy(null);
        }
    }
}
