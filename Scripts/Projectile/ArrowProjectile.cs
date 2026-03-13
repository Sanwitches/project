using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    private Vector3 targetPosition;
    private Unit targetUnit;
    private Vector3 startPosition;
    private Action onArrowHitCallback;
    [SerializeField] private Transform bloodVfxPrefab;
    private float moveSpeed = 6f;
    private float arcHeight = 1.5f; 
    private float distance;
    private float progress = 0f; 
    public void Setup(Unit targetUnit, Action onArrowHitCallback)
    {
        this.onArrowHitCallback = onArrowHitCallback;
        this.targetUnit = targetUnit;
        this.targetPosition = targetUnit.transform.position;
        targetPosition.y += 1f;
        this.startPosition = transform.position;
        distance = Vector3.Distance(startPosition, targetPosition);
    } 

    private void Update()
    {
        progress += (moveSpeed / distance) * Time.deltaTime;
        progress = Mathf.Clamp01(progress);
        Vector3 currentPos = Vector3.Lerp(startPosition, targetPosition, progress);
        float heightOffset = Mathf.Sin(progress * Mathf.PI) * arcHeight;
        currentPos.y += heightOffset;
        Vector3 moveDir = currentPos - transform.position;
        if (moveDir != Vector3.zero)
        {
            transform.up = moveDir; 
        }
        transform.position = currentPos;

        if (progress >= 0.9f)
        {
            if(targetUnit != null)
            {
                targetUnit.Damage(40);
            }
            onArrowHitCallback?.Invoke();
            Destroy(gameObject);
            Instantiate(bloodVfxPrefab, targetPosition, Quaternion.identity);
        }
    }
}
