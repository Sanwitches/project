using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Equipment : MonoBehaviour
{
    [SerializeField] private Transform armorPartsRoot;

    public class ArmorParts
    {
        public string headArmorName;
        public string chestsArmorName;
        public string armsArmorName;
        public string beltsArmorName;
        public string legsArmorName;
        public string feetArmorName;

        public Dictionary<string, string> GetArmorMapping()
        {
            var mapping = new Dictionary<string, string>();
            if (headArmorName != null) mapping["HEAD"] = headArmorName;
            if (chestsArmorName != null) mapping["CHEST"] = chestsArmorName;
            if (armsArmorName != null) mapping["ARMS"] = armsArmorName;
            if (beltsArmorName != null) mapping["BELTS"] = beltsArmorName;
            if (legsArmorName != null) mapping["LEGS"] = legsArmorName;
            if (feetArmorName != null) mapping["FEET"] = feetArmorName;
            return mapping;
        }

    }

    public void EquipmentPutOn(ArmorParts equipments)
    {
        ResetArmorParts();
        var armorMapping = equipments.GetArmorMapping();

        foreach (var kvp in armorMapping)
        {
            string categoryName = kvp.Key;
            string armorName = kvp.Value;

            Transform category = armorPartsRoot.Find(categoryName);
            if (category == null)
            {
                Debug.LogWarning($"未找到装备类别: {categoryName}");
                continue;
            }

            Transform targetArmor = category.Find(armorName);
            if (targetArmor != null)
            {
                targetArmor.gameObject.SetActive(true);
                Debug.Log($"装备成功: {categoryName} -> {armorName}");
            }
            else
            {
                Debug.LogWarning($"在类别 {categoryName} 中未找到装备: {armorName}");
            }
        }

    }

    public void UnequipSlot(string slotName)
    {
        if (armorPartsRoot == null) return;
        Transform category = armorPartsRoot.Find(slotName);
        if (category != null)
        {
            foreach (Transform armorItem in category)
            {
                armorItem.gameObject.SetActive(false);
            }
            Debug.Log($"已卸下 {slotName} 部位的装备");
        }
    }


    private void ResetArmorParts()
    {
        if (armorPartsRoot == null)
        {
            Debug.LogError("armorPartsRoot 为空");
            return;
        }
        ResetObject(armorPartsRoot);
    }

    public static void ResetObject(Transform rootfile)
    {
        if (rootfile == null) return;
        foreach (Transform category in rootfile)
        {
            if (category.childCount == 0) continue;
            foreach (Transform child in category)
            {
                child.gameObject.SetActive(false);
            }
        }
    }

}
