using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFindingUpdater : MonoBehaviour
{
    private void Start()
    {
        DestructibleCrate.OnAnyDestroyed += DestructibleCrate_OnAnyDestroyed;
        DoorPositionToUnit.OnAnyDoorOpened += DoorPositionToUnit_OnAnyDoorOpened;
    } 
    private void DestructibleCrate_OnAnyDestroyed(object sender, EventArgs e)
    {
        DestructibleCrate destructibleCrate = sender as DestructibleCrate;
        PathFinding.Instance.SetIsWalkableGridPosition(destructibleCrate.GetGridPosition(), true);
    }
    private void DoorPositionToUnit_OnAnyDoorOpened(object sender, EventArgs e)
    {
        DoorPositionToUnit doorPositionToUnit = sender as DoorPositionToUnit;
        PathFinding.Instance.SetIsWalkableGridPosition(doorPositionToUnit.GetWalkableGridPosition(), true);
        PathFinding.Instance.SetIsWalkableGridPosition(doorPositionToUnit.GetUnWalkableGridPosition(), false);
    }
}
