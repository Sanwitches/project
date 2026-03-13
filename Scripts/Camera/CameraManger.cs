using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class CameraManger : MonoBehaviour
{
    [SerializeField] private GameObject actionCameraObject;
    [SerializeField] private GameObject RoomCameraObject;
    private void Start()
    {
        BaseAction.OnAnyActionStarted += BaseAction_OnAnyActionStarted;
        BaseAction.OnAnyActionCompleted += BaseAction_OnAnyActionCompleted;
        RoomManager.OnRoomCleared += RoomManager_OnRoomCleared;
        HideActionCamera();
        HideRoomCamera();
    }
    private void ShowActionCamera()
    {
        actionCameraObject.SetActive(true);
    }
    private void HideActionCamera()
    {
        actionCameraObject.SetActive(false);
    }

    private void ShowRoomCamera()
    {
        RoomCameraObject.SetActive(true);
    }
    private void HideRoomCamera()
    {
        RoomCameraObject.SetActive(false);
    }

    private void BaseAction_OnAnyActionStarted(object sender, EventArgs e)
    {
        switch (sender)
        {
            case ShootAction shootAction:
                SetupActionCamera(shootAction.GetUnit(), shootAction.GetTargetUnit(), 2.5f, 1f);
                break;
            case SwordAction swordAction:
                SetupActionCamera(swordAction.GetUnit(), swordAction.GetTargetUnit(), 2.5f, 7f);
                break;
        }
    }
    private void BaseAction_OnAnyActionCompleted(object sender, EventArgs e)
    {
        switch (sender)
        {
            case ShootAction shootAction:
                HideActionCamera();
                break;
            case SwordAction swordAction:
                HideActionCamera();
                break;
        }
    }

    private void RoomManager_OnRoomCleared(object sender, EventArgs e)
    {
        RoomManager roomManager= sender as RoomManager;
        StartCoroutine(SetupRoomCamera(roomManager));;
    }
     private IEnumerator SetupRoomCamera(RoomManager roomManager)
    {
        RoomManager nextRoom = roomManager.GetNextRoom();
        if (nextRoom != null)
        {
            Vector3 nextRoomWorldPos = nextRoom.GetWorldPositon();
            Vector3 RoomCameraPosition = nextRoomWorldPos + Vector3.up * 10f - Vector3.forward * 20f;
            RoomCameraObject.transform.position = RoomCameraPosition;
            RoomCameraObject.transform.LookAt(nextRoomWorldPos);
            yield return new WaitForSeconds(2f);
            ShowRoomCamera();
            yield return new WaitForSeconds(3f);
            HideRoomCamera();
        }
    }



    private void SetupActionCamera(Unit actionUnit, Unit targetUnit, float backDist, float sideDist)
    {
        Vector3 cameraHeight = Vector3.up * 1.5f; 
        Vector3 targetAimHeight = Vector3.up * 1.7f; 
    
        Vector3 unitWorldPos = actionUnit.GetWorldPosition();
        Vector3 targetWorldPos = targetUnit.GetWorldPosition();

        Vector3 shootDir = (targetWorldPos - unitWorldPos).normalized;
        Vector3 sideOffsetDir = Quaternion.Euler(0, 90, 0) * shootDir;

        Vector3 actionCameraPosition = unitWorldPos + cameraHeight - (shootDir * backDist) + (sideOffsetDir * sideDist);

        actionCameraObject.transform.position = actionCameraPosition;
    
        actionCameraObject.transform.LookAt(targetWorldPos + targetAimHeight);

        ShowActionCamera();
    }

}
