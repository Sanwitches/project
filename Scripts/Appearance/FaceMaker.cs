using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceMaker : MonoBehaviour
{
    [SerializeField] private Transform facePartsRoot;
    // Start is called before the first frame update
        public class FaceParts
    {
        public string NosesPartName;
        public string HairsPartName;
        public string FaceHairsPartName;
        public string EyesPartName;
        public string EyeBrowsPartName;
        public string EarsPartName;

        public Dictionary<string, string> GetFacialFeaturesMapping()
        {
            var mapping = new Dictionary<string, string>();
            if (NosesPartName != null) mapping["NOSES"] = NosesPartName;
            if (HairsPartName != null) mapping["HAIRS"] = HairsPartName;
            if (FaceHairsPartName != null) mapping["FACE HAIRS"] = FaceHairsPartName;
            if (EyesPartName != null) mapping["EYES"] = EyesPartName;
            if (EyeBrowsPartName != null) mapping["EYEBROWS"] = EyeBrowsPartName;
            if (EarsPartName != null) mapping["EARS"] = EarsPartName;
            return mapping;
        }

    }


        public void FacePartMaker(FaceParts facialFeatures)
    {
        RandomFaceParts();
        var faceMapping = facialFeatures.GetFacialFeaturesMapping();

        foreach (var kvp in faceMapping)
        {
            string categoryName = kvp.Key; // "NOSES", "HAIRS" 等
            string facialFeaturesName = kvp.Value;

            // 查找对应的类别
            Transform category = facePartsRoot.Find(categoryName);
            if (category == null)
            {
                Debug.LogWarning($"未找到面貌类别: {categoryName}");
                continue; // 跳过这个类别
            }

            // 在类别下查找具体的五官
            Transform targetfacialFeatures = category.Find(facialFeaturesName);
            if (targetfacialFeatures != null)
            {
                targetfacialFeatures.gameObject.SetActive(true);
                Debug.Log($"变化成功: {categoryName} -> {facialFeaturesName}");
            }
            else
            {
                Debug.LogWarning($"在类别 {categoryName} 中未找到该面貌: {facialFeaturesName}");
            }
        }

    }

    private void RandomFaceParts()
    {
        if (facePartsRoot == null)
        {
            Debug.LogError("facePartsRoot 为空");
            return;
        }
        RandomObject(facePartsRoot);
    }
    public static void RandomObject(Transform rootfile)
    {
        if (rootfile == null) return;
        foreach (Transform category in rootfile)
        {
            if (category.childCount == 0) continue;
            foreach (Transform child in category)
            {
                child.gameObject.SetActive(false);
            }
            int rand = Random.Range(0, category.childCount);
            category.GetChild(rand).gameObject.SetActive(true);
        }
    }

}
