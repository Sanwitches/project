using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PathFinding : MonoBehaviour
{
    private const int MOVE_STRAIGHT_COST = 10;
    private const int MOVE_DIAGONAL_COST = 14;
    [SerializeField] private Transform gridDebugObjectPrefeb;
    [SerializeField] private LayerMask obstacleLayerMask;
    public static PathFinding Instance { get; private set; }
    private int width;
    private int height;

    private float cellSize;
    private GridSystem<PathNode> gridSystem;

    private void Awake()
    {
        Instance = this;

    }

    public void Setup(int width, int height, float cellSize)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        gridSystem = new GridSystem<PathNode>(width, height, cellSize,
            (GridSystem<PathNode> g, GridPosition gridPosition) => new PathNode(gridPosition));
        gridSystem.CreateDebugObjects(gridDebugObjectPrefeb);
        for(int x = 0; x < width; x++)
        {
            for(int z = 0; z < height; z++)
            {
                GridPosition gridPosition = new GridPosition(x, z);
                Vector3 worldPosition = LevelGrid.Instance.LG_GetWorldPosition(gridPosition);
                float raycastOffsetDistance = 5f;

                Vector3 boxSize = new Vector3(cellSize * 0.45f, 0.1f, cellSize * 0.45f);
                if (Physics.BoxCast(
                    worldPosition + Vector3.down * raycastOffsetDistance, 
                    boxSize,                                              
                    Vector3.up,                                          
                    Quaternion.identity,                                  
                    raycastOffsetDistance * 2,                            
                    obstacleLayerMask))                                   
                {
                    GetNode(gridPosition).SetIsWalkable(false);
                }
            }
        }
    }



    public List<GridPosition> FindPath(GridPosition startGridPosition, GridPosition endGridPosition, out int pathLength)
    {
        List<PathNode> openList = new List<PathNode>();
        List<PathNode> closedList = new List<PathNode>();

        PathNode startNode = gridSystem.GetGridObject(startGridPosition);
        PathNode endNode = gridSystem.GetGridObject(endGridPosition);

        openList.Add(startNode);

        for(int x = 0; x < gridSystem.GetWidth(); x++)
        {
            for(int z = 0; z < gridSystem.GetHeight(); z++)
            {
                GridPosition gridPosition = new GridPosition(x, z);
                PathNode pathNode = gridSystem.GetGridObject(gridPosition);
                pathNode.SetGCost(int.MaxValue);
                pathNode.SetHCost(0);
                pathNode.CalculateFCost();
                pathNode.ResetCameFromPathNode();
            }
        }

        startNode.SetGCost(0);
        startNode.SetHCost(CaculateDistanceCost(startGridPosition,endGridPosition));
        startNode.CalculateFCost();

        while(openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCostPathNode(openList);
            if(currentNode == endNode)
            {
                pathLength = endNode.GetFCost();
                return CalculatePath(endNode);
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);

            foreach(PathNode neighbourNode in GetNeighbourList(currentNode))
            {
                if(closedList.Contains(neighbourNode)) continue;

                int tentativeGCost = currentNode.GetGCost() + CaculateDistanceCost(currentNode.GetGridPosition(), neighbourNode.GetGridPosition());
                if(tentativeGCost < neighbourNode.GetGCost())
                {
                    neighbourNode.SetCameFromPathNode(currentNode);
                    neighbourNode.SetGCost(tentativeGCost);
                    neighbourNode.SetHCost(CaculateDistanceCost(neighbourNode.GetGridPosition(), endGridPosition));
                    neighbourNode.CalculateFCost();

                    if(!openList.Contains(neighbourNode))
                    {
                        openList.Add(neighbourNode);
                    }
                }
            }
        }
        pathLength = 0;
        return null;
    }




    public int CaculateDistanceCost(GridPosition a, GridPosition b)
    {
        int xDistance = Mathf.Abs(a.x - b.x);
        int zDistance = Mathf.Abs(a.z - b.z);
        int remaining = Mathf.Abs(xDistance - zDistance);
        return MOVE_DIAGONAL_COST * Mathf.Min(xDistance, zDistance) + MOVE_STRAIGHT_COST * remaining;
    }


    private PathNode GetLowestFCostPathNode(List<PathNode> pathNodeList)
    {
        PathNode lowestFCostPathNode = pathNodeList[0];
        for(int i = 1; i < pathNodeList.Count; i++)
        {
            if(pathNodeList[i].GetFCost() < lowestFCostPathNode.GetFCost())
            {
                lowestFCostPathNode = pathNodeList[i];
            }
        }
        return lowestFCostPathNode;
    }

    private List<PathNode> GetNeighbourList(PathNode currentNode)
    {
        List<PathNode> neighbourList = new List<PathNode>();

        GridPosition gridPosition = currentNode.GetGridPosition();

        for(int x = -1; x <= 1; x++)
        {
            for(int z = -1; z <= 1; z++)
            {
                if(x == 0 && z == 0)
                {
                    continue;
                }

                GridPosition neighbourGridPosition = gridPosition + new GridPosition(x, z);
                if(!gridSystem.IsValidGridPosition(neighbourGridPosition) || !gridSystem.GetGridObject(neighbourGridPosition).IsWalkable())
                {
                    continue;
                }
                neighbourList.Add(GetNode(neighbourGridPosition));
            }
        }
        return neighbourList;
    }
    private PathNode GetNode(GridPosition gridPosition)
    {
        return gridSystem.GetGridObject(gridPosition);
    }

    private List<GridPosition> CalculatePath(PathNode endNode)
    {
        List<GridPosition> path = new List<GridPosition>();
        path.Add(endNode.GetGridPosition());
        PathNode currentNode = endNode;
        while(currentNode.GetCameFromPathNode() != null)
        {
            currentNode = currentNode.GetCameFromPathNode();
            path.Add(currentNode.GetGridPosition());
        }
        path.Reverse();
        return path;
    }
    public bool IsWalkableGridPosition(GridPosition gridPosition)
    {
        return gridSystem.GetGridObject(gridPosition).IsWalkable();
    }
    public void SetIsWalkableGridPosition(GridPosition gridPosition, bool isWalkable)
    {
        gridSystem.GetGridObject(gridPosition).SetIsWalkable(isWalkable);
    }    

    public bool HasPath(GridPosition startGridPosition, GridPosition endGridPosition)
    {
        return FindPath(startGridPosition, endGridPosition, out int pathLength) != null;
    }

    public int GetPathLength(GridPosition startGridPosition, GridPosition endGridPosition)
    {
        FindPath(startGridPosition, endGridPosition, out int pathLength);
        return pathLength;
    }
}
