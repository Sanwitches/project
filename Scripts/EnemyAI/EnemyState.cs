using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyState : MonoBehaviour
{
    private bool isAwake = false;

    public void SetAwake(bool isAwake)
    {
        this.isAwake = isAwake;
    }
    public bool GetAwake()
    {
        return isAwake;
    }
}
