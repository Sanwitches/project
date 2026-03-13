using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class ScreenShakeActions : MonoBehaviour
{
    private void Start()
    {
        FireBallProjectile.OnAnyFireBallHit += FireBallProjectile_OnAnyFireBallHit;
        SwordAction.onAnySwordHit += SwordAction_OnAnySwordHit;
    }

    private void FireBallProjectile_OnAnyFireBallHit(object sender, EventArgs e)
    {
        ScreenShake.Instance.Shake(5f);
    }
    private void SwordAction_OnAnySwordHit(object sender, EventArgs e)
    {
        ScreenShake.Instance.Shake(1f);
    }
}
