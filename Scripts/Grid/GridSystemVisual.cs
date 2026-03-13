using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using JetBrains.Annotations;
public class GridSystemVisul : MonoBehaviour
{
    [SerializeField] private Transform gridSystemVisualSinglePrefab;
    private GridSystemVisualSingle[,] gridSystemVisualSingleArray;
    private GridPosition lastMouseGridPosition;
    public static GridSystemVisul Instance { get; private set;}

    public enum GridVisualType
    {
        White,
        Blue,
        Red,
        RedSoft,
        Yellow
    }

    [Serializable] public struct GridVisualTypeMaterial{
        public GridVisualType gridVisualType;
        public Material material;
    }

    [SerializeField] private List<GridVisualTypeMaterial> gridVisualTypeMaterialList;



    private void Awake()
    {
        Instance = this;
    }




    private void Start()
    {
        gridSystemVisualSingleArray = new GridSystemVisualSingle[LevelGrid.Instance.LG_GetWidth(), LevelGrid.Instance.LG_GetHeight()];
        for (int x = 0; x < LevelGrid.Instance.LG_GetWidth(); x++)
        {
            for (int z = 0; z < LevelGrid.Instance.LG_GetHeight(); z++)
            {
                GridPosition gridPosition = new GridPosition(x, z);
                Transform gridSystemVisualSingleTransform = Instantiate(gridSystemVisualSinglePrefab, LevelGrid.Instance.LG_GetWorldPosition(gridPosition), Quaternion.identity);
                gridSystemVisualSingleArray[x, z] = gridSystemVisualSingleTransform.GetComponent<GridSystemVisualSingle>();
            }
        }
        UnitActionSystem.Instance.OnSelectedActionChanged += UnitActionSystem_OnSelectedActionChanged;
        LevelGrid.Instance.OnAnyUnitMovedGridPosition += LevelGrid_OnAnyUnitMovedGridPosition;
        UpdateGridVisual();
    }

    private void Update()
    {
        BaseAction selectedAction = UnitActionSystem.Instance.GetSelectedAction();
        GridPosition mouseGridPosition = LevelGrid.Instance.LG_GetGridPosition(MouseWorld.GetPosition());
        switch (selectedAction)
        {
            case MoveAction moveAction:
                break;
            case SpinAction spinAction:
                break;
            case ShootAction shootAction:
                break;
            case FireBallAction fireBallAction:
                if (mouseGridPosition != lastMouseGridPosition)
                {
                    lastMouseGridPosition = mouseGridPosition;
                    UpdateGridVisual();
                }
                break;
            case SwordAction swordAction:
                break;
        }
    }

    public void HideAllGridPosition()
    {        
        for (int x = 0; x < LevelGrid.Instance.LG_GetWidth(); x++)
        {
            for (int z = 0; z < LevelGrid.Instance.LG_GetHeight(); z++)
            {
                gridSystemVisualSingleArray[x, z].Hide();
            }
        }
    }
    public void ShowGridPositionList(List<GridPosition> gridPositionList, GridVisualType gridVisualType)
    {
        foreach (GridPosition gridPosition in gridPositionList)
        {
            gridSystemVisualSingleArray[gridPosition.x, gridPosition.z].Show(GetGridVisualTypeMaterial(gridVisualType));
        }
    }
    private void ShowGridPositionRange(GridPosition gridPosition, int range, GridVisualType gridVisualType)
    {
        List<GridPosition> gridPositionList = new List<GridPosition>();
        for (int x = -range; x <= range; x++)
        {
            for (int z = -range; z <= range; z++)
            {
                GridPosition testGridPosition = gridPosition + new GridPosition(x, z);
                if (!LevelGrid.Instance.LG_IsValidGridPosition(testGridPosition))
                {
                    continue;
                }
                int testDistance = Mathf.Abs(x) + Mathf.Abs(z);
                if (testDistance > range)
                {
                    continue;
                }
                gridPositionList.Add(testGridPosition);
            }
        }
        ShowGridPositionList(gridPositionList, gridVisualType);
    }    

    private void UpdateGridVisual()
    {
        HideAllGridPosition();
        BaseAction selectedAction = UnitActionSystem.Instance.GetSelectedAction();
        Unit selectedUnit = UnitActionSystem.Instance.GetSelectedUnit();
        GridVisualType gridVisualType;
        switch (selectedAction)
        {
            default:
            case MoveAction moveAction:
                gridVisualType = GridVisualType.White;
                break;
            case SpinAction spinAction:
                gridVisualType = GridVisualType.Blue;
                break;
            case ShootAction shootAction:
                gridVisualType = GridVisualType.Red;
                ShowGridPositionRange(selectedUnit.Unit_GetGridPosition(), shootAction.GetMaxShootDistance(), GridVisualType.RedSoft);
                break;
            case FireBallAction fireBallAction:
                gridVisualType = GridVisualType.Yellow;
                break;
            case SwordAction swordAction:
                gridVisualType = GridVisualType.Red;
                ShowGridPositionRange_squa(selectedUnit.Unit_GetGridPosition(), swordAction.GetMaxAttackDistance(), GridVisualType.RedSoft);
                break;
        }
        if(selectedAction != null)
        {
            ShowGridPositionList(selectedAction.GetValidActionGridPositionList(), gridVisualType);
        }
        if (selectedAction is FireBallAction fireBallActionRef)
        {
            GridPosition mouseGridPosition = LevelGrid.Instance.LG_GetGridPosition(MouseWorld.GetPosition());
            if (fireBallActionRef.GetValidActionGridPositionList().Contains(mouseGridPosition))
            {
                ShowGridPositionArea(mouseGridPosition, 4f, GridVisualType.Red);
            }
        }
    }

    private void UnitActionSystem_OnSelectedActionChanged(object sender, EventArgs e)
    {
        UpdateGridVisual();
    }
    private void LevelGrid_OnAnyUnitMovedGridPosition(object sender, EventArgs e)
    {
        UpdateGridVisual();
    }

    private Material GetGridVisualTypeMaterial(GridVisualType gridVisualType)
    {
        foreach (GridVisualTypeMaterial gridVisualTypeMaterial in gridVisualTypeMaterialList)
        {
            if (gridVisualTypeMaterial.gridVisualType == gridVisualType)
            {
                return gridVisualTypeMaterial.material;
            }
        }
        Debug.LogError("Could not find GridVisualTypeMaterial for GridVisualType " + gridVisualType);
        return null;
    }
    private void ShowGridPositionArea(GridPosition centerGridPosition, float radius, GridVisualType gridVisualType)
    {
        List<GridPosition> gridPositionList = new List<GridPosition>();
        int range = Mathf.CeilToInt(radius / 2f); 
        for (int x = -range; x <= range; x++)
        {
            for (int z = -range; z <= range; z++)
            {
                GridPosition testGridPosition = centerGridPosition + new GridPosition(x, z);
                if (!LevelGrid.Instance.LG_IsValidGridPosition(testGridPosition)) continue;
                float distance = Vector3.Distance(
                LevelGrid.Instance.LG_GetWorldPosition(centerGridPosition),
                LevelGrid.Instance.LG_GetWorldPosition(testGridPosition)
                );

                if (distance <= radius)
                {
                    gridPositionList.Add(testGridPosition);
                }
            }
        }
        ShowGridPositionList(gridPositionList, gridVisualType);
    }


    private void ShowGridPositionRange_squa(GridPosition gridPosition, int range, GridVisualType gridVisualType)
    {
        List<GridPosition> gridPositionList = new List<GridPosition>();
        for (int x = -range; x <= range; x++)
        {
            for (int z = -range; z <= range; z++)
            {
                GridPosition testGridPosition = gridPosition + new GridPosition(x, z);
                if (!LevelGrid.Instance.LG_IsValidGridPosition(testGridPosition))
                {
                    continue;
                }
                gridPositionList.Add(testGridPosition);
            }
        }
        ShowGridPositionList(gridPositionList, gridVisualType);
    } 
}
