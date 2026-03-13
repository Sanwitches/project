using System;
using UnityEngine;

public class UnitEquipment : MonoBehaviour
{
    [SerializeField] private Unit unit; 
    [SerializeField] private Animator animator;

    [SerializeField] private GameObject defaultWeaponObject;
    [SerializeField] private AnimatorOverrideController defaultOverrideController;

    private GameObject currentWeaponInstance;

    private void Start()
    {
        UnitActionSystem.Instance.OnSelectedActionChanged += UnitActionSystem_OnSelectedActionChanged;
        EquipWeapon(defaultWeaponObject, defaultOverrideController, false);
    }

    private void UnitActionSystem_OnSelectedActionChanged(object sender, EventArgs e)
    {
        if (UnitActionSystem.Instance.GetSelectedUnit() == unit)
        {
            BaseAction selectedAction = UnitActionSystem.Instance.GetSelectedAction();
            
            if (selectedAction != null)
            {
                EquipWeapon(
                    selectedAction.actionWeaponPrefab, 
                    selectedAction.actionOverrideController, 
                    selectedAction.forceUnarmed
                );
            }
        }
    }
    public void EquipWeapon(GameObject weaponObject, AnimatorOverrideController overrideController, bool forceUnarmed)
    {
        
        if (weaponObject == null && overrideController == null && !forceUnarmed)
        {
            return; 
        }
        if (currentWeaponInstance != null)
        {
            currentWeaponInstance.SetActive(false);
        }
        if (forceUnarmed)
        {
            currentWeaponInstance = null;
        }
        else if (weaponObject != null)
        {
            currentWeaponInstance = weaponObject;
            currentWeaponInstance.SetActive(true);
        }
        if (overrideController != null)
        {
            animator.runtimeAnimatorController = overrideController;
        }
    }
}

