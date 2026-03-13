using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class FireBallProjectile : MonoBehaviour
{
    private Vector3 targetPosition;
    private Action onFireBallHitCallback;
    public static EventHandler OnAnyFireBallHit;

    private Vector3 positionXZ;
    [SerializeField] private Transform explosionVfxPrefab;
    [SerializeField] private AnimationCurve arcYAnimationCurve;
    private float moveSpeed = 15f;
    private float totalDistance;
    private float damageRadius = 4f;
    public void Setup(Vector3 targetPosition, Action onFireBallHitCallback)
    {
        this.onFireBallHitCallback = onFireBallHitCallback;
        this.targetPosition = targetPosition;
        positionXZ = transform.position;
        positionXZ.y = 0f;
        totalDistance = Vector3.Distance(positionXZ, targetPosition);
    } 

    private void Update()
    {

        Vector3 moveDir = (targetPosition - positionXZ).normalized;
        if (moveDir != Vector3.zero)
        {
            transform.forward = moveDir;
        }
        float maxHeight = totalDistance / 4f;
        positionXZ += moveDir * moveSpeed * Time.deltaTime;
        float distance = Vector3.Distance(positionXZ, targetPosition);
        float distanceNormalized = 1 - distance / totalDistance;
        float positionY = arcYAnimationCurve.Evaluate(distanceNormalized) * maxHeight;
        transform.position = new Vector3(positionXZ.x, positionY, positionXZ.z);
        float reachedTargetDistance = .2f;
        if (Vector3.Distance(positionXZ, targetPosition) < reachedTargetDistance)
        {
            Collider[] colliderArray = Physics.OverlapSphere(targetPosition, damageRadius);
            foreach(Collider collider in colliderArray)
            {
                if(collider.TryGetComponent<Unit>(out Unit targetUnit))
                {
                    targetUnit.Damage(30);
                }
                if(collider.TryGetComponent<DestructibleCrate>(out DestructibleCrate destructibleCrate))
                {
                    destructibleCrate.DestroyCrate();
                }
            }

            onFireBallHitCallback?.Invoke();
            OnAnyFireBallHit?.Invoke(this,EventArgs.Empty); 
            Destroy(gameObject);
            Instantiate(explosionVfxPrefab, targetPosition, Quaternion.identity);
        }
    }
    public int GetDamageRadius()
    {
        return (int)damageRadius;
    }
}
