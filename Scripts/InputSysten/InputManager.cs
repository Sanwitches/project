using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    public Vector2 GetMouseScreenPosition()
    {
        return Input.mousePosition;
    }
    public bool IsMouseButtonDown_0()
    {
        return Input.GetMouseButtonDown(0);
    }

        public bool IsButtonDown_LeftShift()
    {
        return Input.GetKey(KeyCode.LeftShift);
    }

    public Vector2 GetCameraMoveVector()
    {
        
        Vector2 InputMoveDir = new Vector2(0, 0);
        if (Input.GetKey(KeyCode.W))
        {
            InputMoveDir.y += +1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            InputMoveDir.y += -1f;
        }
        if (Input.GetKey(KeyCode.A))
        {
            InputMoveDir.x += -1f;
        }
        if (Input.GetKey(KeyCode.D))
        {
            InputMoveDir.x += +1f;
        }
        return InputMoveDir;
    }

    public float GetCameraRotateAmount()
    {
        float rotateAmount = 0f;
        if (Input.GetKey(KeyCode.Q))
        {
            rotateAmount = -1f;
        }
        if (Input.GetKey(KeyCode.E))
        {
            rotateAmount = +1f;
        }
        return rotateAmount;
    }

    public float GetCameraZoomAmount()
    {
        float zoomAmount = 0f;
        if(Input.mouseScrollDelta.y > 0)
        {
            zoomAmount = -1f;
        }
        if(Input.mouseScrollDelta.y < 0)
        {
            zoomAmount = +1f;
        }
        return zoomAmount;
    }
}
