using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UnitAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform arrowPrefab;
    [SerializeField] private Transform fireBallPrefab;

    [SerializeField] private Transform ShootPointTransform;
    [SerializeField] private Transform ThrowPointTransform;
    private ShootAction shootAction;
    private FireBallAction fireBallAction;
    private SwordAction swordAction;
    private void Awake()
    {
        if(TryGetComponent<MoveAction>(out MoveAction moveAction))
        {
            moveAction.OnStartWalking += MoveAction_OnStartWalking;
            moveAction.OnStartRunning += MoveAction_OnStartRunning;
            moveAction.OnStopMoving += MoveAction_OnStopMoving;
        }
        if(TryGetComponent<ShootAction>(out shootAction))
        {
            shootAction.OnShoot += ShootAction_OnShoot;
        }
        if (TryGetComponent<FireBallAction>(out fireBallAction))
        {
            fireBallAction.OnThrow += FireBallAction_OnThrow;
        }
        if(TryGetComponent<SwordAction>(out swordAction))
        {
            swordAction.OnSwordAttack += SwordAction_OnSwordAttack;
        }
    }
    private void MoveAction_OnStartWalking(object sender, EventArgs e)
    {
        animator.SetBool("IsWalking",true);
        animator.SetBool("IsRunning",false);
    }
    private void MoveAction_OnStartRunning(object sender, EventArgs e)
    {
        animator.SetBool("IsRunning",true);
        animator.SetBool("IsWalking",false);
    }
    private void MoveAction_OnStopMoving(object sender, EventArgs e)
    {
        animator.SetBool("IsWalking",false);
        animator.SetBool("IsRunning",false);
    }
    private void ShootAction_OnShoot(object sender, EventArgs e)
    {
        animator.SetTrigger("Shoot");
    }

    private void FireBallAction_OnThrow(object sender, EventArgs e)
    {
        animator.SetTrigger("Throw_FireBall");
    }

    private void SwordAction_OnSwordAttack(object sender, EventArgs e)
    {
        animator.SetTrigger("Sword_Attack");
    }

    public void ShootArrow()
    {
        Transform arrowTransform = Instantiate(arrowPrefab, ShootPointTransform.position, ShootPointTransform.rotation);
        ArrowProjectile arrowProjectile = arrowTransform.GetComponent<ArrowProjectile>();
        Unit targetUnit = shootAction.GetTargetUnit();
        arrowProjectile.Setup(targetUnit, shootAction.OnArrowHit);
    }

    public void FireBall()
    {
        Transform fireBallTransform = Instantiate(fireBallPrefab, ThrowPointTransform.position, Quaternion.identity);
        FireBallProjectile fireBallProjectile = fireBallTransform.GetComponent<FireBallProjectile>();
        Vector3 targetPosition = fireBallAction.GetTargetPosition();
        fireBallProjectile.Setup(targetPosition, fireBallAction.OnFireBallHit);        
    }
}
