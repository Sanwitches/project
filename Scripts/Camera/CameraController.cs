using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
public class CameraController : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera cinemachineVirtualCamera;
    private const float MIN_FOLLOW_Y_OFFSET = 3f;
    private const float MAX_FOLLOW_Y_OFFSET = 12f;
    private const float MIN_FOLLOW_Z_OFFSET = -14f;
    private const float MAX_FOLLOW_Z_OFFSET = -5f;

    private const float MIN_TRANSFORM_X_OFFSET = -10f;
    private const float MAX_TRANSFORM_X_OFFSET = 60f;
    private const float MIN_TRANSFORM_Z_OFFSET = -10f;
    private const float MAX_TRANSFORM_Z_OFFSET = 60f;

    private Vector3 targetFollowOffset;
    private CinemachineTransposer cinemachineTransposer;
    private void Start()
    {
        cinemachineTransposer = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTransposer>();
        targetFollowOffset = cinemachineTransposer.m_FollowOffset;
    }
    private void Update()
    {
        HandleMovement();
        HandleRotation();
        HandleZoom();
    }


    private void HandleMovement()
    {
        Vector2 InputMoveDir = InputManager.Instance.GetCameraMoveVector();
        float moveSpeed = 10f;
        Vector3 moveVector = transform.forward * InputMoveDir.y + transform.right * InputMoveDir.x;
        Vector3 newPosition = transform.position + moveVector * moveSpeed * Time.deltaTime;
        newPosition.x = Mathf.Clamp(newPosition.x, MIN_TRANSFORM_X_OFFSET, MAX_TRANSFORM_X_OFFSET);
        newPosition.z = Mathf.Clamp(newPosition.z, MIN_TRANSFORM_Z_OFFSET, MAX_TRANSFORM_Z_OFFSET);
        transform.position = newPosition;
    }

    private void HandleRotation()
    {
        Vector3 rotationDir = new Vector3(0, 0, 0);
        rotationDir.y = InputManager.Instance.GetCameraRotateAmount();
        float rotationspeed = 100f;
        transform.eulerAngles += rotationDir * rotationspeed * Time.deltaTime;
    }

    private void HandleZoom()
    {        
        float zoomIncreaseAmount = 1f;
        targetFollowOffset.y += InputManager.Instance.GetCameraZoomAmount() * zoomIncreaseAmount;
        targetFollowOffset.z -= InputManager.Instance.GetCameraZoomAmount() * zoomIncreaseAmount;

        float zoomSpeed = 5f;
        targetFollowOffset.y = Mathf.Clamp(targetFollowOffset.y, MIN_FOLLOW_Y_OFFSET, MAX_FOLLOW_Y_OFFSET);
        targetFollowOffset.z = Mathf.Clamp(targetFollowOffset.z, MIN_FOLLOW_Z_OFFSET, MAX_FOLLOW_Z_OFFSET);
        cinemachineTransposer.m_FollowOffset = Vector3.Lerp(cinemachineTransposer.m_FollowOffset,targetFollowOffset, Time.deltaTime * zoomSpeed);
    }  
}
