using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UnitRagdollSpwan : MonoBehaviour
{
    [SerializeField] private Transform ragdollPrefab;
    [SerializeField] private Transform oringinalRootBone;
    [SerializeField] private Transform oringinalRootEquip;
    [SerializeField] private Transform oringinalRootFacePart;

    private HealthSystem healthSystem;
    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        healthSystem.OnDead += HealthSystem_OnDead;
    }
    private void HealthSystem_OnDead(object sender, EventArgs e)
    {
        Collider unitCollider = GetComponent<Collider>();
        if (unitCollider != null) {
            unitCollider.enabled = false; 
        }
        Transform ragdollTransform = Instantiate(ragdollPrefab, transform.position, transform.rotation);
        UnitRagdoll unitRagdoll = ragdollTransform.GetComponent<UnitRagdoll>();
        unitRagdoll.Setup(oringinalRootBone,oringinalRootEquip,oringinalRootFacePart);
    }
}
