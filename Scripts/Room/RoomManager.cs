using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.ComponentModel;

public class RoomManager : MonoBehaviour
{
    public static event EventHandler OnRoomCleared;
    [SerializeField] private RoomManager nextRoom;
    [SerializeField] private List<DoorPositionToUnit> doorsToOpen; 
    public List<Unit> roomEnemyList;

    private bool isRoomCleared = false;
    private bool isAwakeAtStart = false;
    private bool isActionCompleted = true;

    private void Start()
    {
        BaseAction.OnAnyActionCompleted += BaseAction_OnAnyActionCompleted;
        roomEnemyList = new List<Unit>();
        ScanEnemiesInRoom();
        foreach (Unit enemy in roomEnemyList)
        {
            if (enemy != null)
            {
                EnemyState enemyState = enemy.GetComponent<EnemyState>();
                enemyState.SetAwake(isAwakeAtStart);
            }
        }
    }

    private void Update()
    {
        if(isRoomCleared) return;
        roomEnemyList.RemoveAll(enemy => enemy == null);
        if (roomEnemyList.Count == 0)
        {
            BaseAction_OnAnyActionCompleted(this, EventArgs.Empty);
            if (isActionCompleted)
            {
                ClearRoom();
                OnRoomCleared?.Invoke(this, EventArgs.Empty);
            }
            isActionCompleted = false;
        }
    }

    private void ClearRoom()
    {
        isRoomCleared = true;
        if(doorsToOpen != null)
        {
            foreach (DoorPositionToUnit door in doorsToOpen)
            {
                door.StartRotating();
            }
        }
        if (nextRoom != null)
        {
            nextRoom.WakeUpRoom();
        }
    }

    private void WakeUpRoom()
    {
        if (isRoomCleared) return;

        foreach (Unit enemy in roomEnemyList)
        {
            if (enemy != null)
            {
                EnemyState enemyState = enemy.GetComponent<EnemyState>();
                enemyState.SetAwake(true);
            }
        }
    }

    private void ScanEnemiesInRoom()
    {
        roomEnemyList.Clear();
        BoxCollider boxCollider = GetComponent<BoxCollider>();
        Unit[] allUnits = FindObjectsOfType<Unit>();

        foreach (Unit unit in allUnits)
        {
            if (!unit.IsEnemy()) continue;
            if (boxCollider.bounds.Contains(unit.transform.position))
            {
                roomEnemyList.Add(unit);
            }
        }
    }

    private void BaseAction_OnAnyActionCompleted(object sender, EventArgs e)
    {
        isActionCompleted = true;
    }

    public RoomManager GetNextRoom()
    {
        return nextRoom;
    }

    public Vector3 GetWorldPositon()
    {
        return transform.position;
    }
}
