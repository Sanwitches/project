using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using System;
public class DoorPositionToUnit : MonoBehaviour
{
    private bool isLeft = false;
    private bool isOpening = false;
    private Quaternion targetRotation;
    public static event EventHandler OnAnyDoorOpened;
    GridPosition walkableGridPosition;
    GridPosition unWalkableGridPosition;
    private void Start()
    {
        Vector3 walkablePosition = transform.position + transform.right * 1;
        Vector3 unwalkablePosition = transform.position + transform.forward * 2;
        walkableGridPosition = LevelGrid.Instance.LG_GetGridPosition(walkablePosition);
        unWalkableGridPosition = LevelGrid.Instance.LG_GetGridPosition(unwalkablePosition);
    }
    private void Update()
    {
        if (isOpening)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 0.7f);
            if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
            {
                transform.rotation = targetRotation;
                isOpening = false;
            }
            OnAnyDoorOpened.Invoke(this, EventArgs.Empty);
        }
    }
    public void SetPosition(bool isLeft)
    {
        this.isLeft = isLeft;
    }
    public bool GetPosition()
    {
        return isLeft;
    }
    public GridPosition GetWalkableGridPosition()
    {

        return  walkableGridPosition;
    }

    public GridPosition GetUnWalkableGridPosition()
    {

        return  unWalkableGridPosition;
    }

    public void StartRotating()
    {
        StartCoroutine(DelayedRotation());
    }

    private IEnumerator DelayedRotation()
    {
        yield return new WaitForSeconds(2f);
        float rotationAngle = isLeft ? -90f : 90f;
        targetRotation = transform.rotation * Quaternion.Euler(0, rotationAngle, 0);
        isOpening = true;
    }


}
