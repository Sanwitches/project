using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeftDoorGroup : MonoBehaviour
{
    private void Awake()
    {
        ApplyAttributeToChildren();
    }

    public void ApplyAttributeToChildren()
    {
        DoorPositionToUnit[] allChildDoors = GetComponentsInChildren<DoorPositionToUnit>(true);

        foreach (DoorPositionToUnit door in allChildDoors)
        {
            door.SetPosition(true);
        }
    }
}
