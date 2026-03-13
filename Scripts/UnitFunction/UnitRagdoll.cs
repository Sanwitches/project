using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class UnitRagdoll : MonoBehaviour
{
    [SerializeField] private Transform ragdollRootBone;
    [SerializeField] private Transform ragdollRootEquip;
    [SerializeField] private Transform ragdollRootFacePart;

    public void Setup(Transform originalRootBone, Transform originalRootEquip, Transform originalRootFacePart)
    {
        MatchAllChildTransforms(originalRootBone, ragdollRootBone);
        MatchAllChildTransforms(originalRootEquip, ragdollRootEquip);
        MatchAllChildTransforms(originalRootFacePart, ragdollRootFacePart);
        transform.position += Vector3.up * 0.85f;
        StartCoroutine(ApplyForceAfterPhysicsUpdate());
    }
    private void MatchAllChildTransforms(Transform root, Transform clone)
    {
        foreach (Transform child in root)
        {
            Transform cloneChild = clone.Find(child.name);
            if (cloneChild != null)
            {
                cloneChild.position = child.position;
                cloneChild.rotation = child.rotation;
                cloneChild.gameObject.SetActive(child.gameObject.activeSelf);
                MatchAllChildTransforms(child, cloneChild);
            }
        }
    }
    private IEnumerator ApplyForceAfterPhysicsUpdate()
    {
        yield return new WaitForFixedUpdate();
        Vector3 randomDir = new Vector3(Random.Range(-1f, +1f), 0f, Random.Range(-1f, +1f));
        Vector3 explosionPosition = transform.position + randomDir;
        ApplyExplosionForceToRagdoll(ragdollRootBone, 0.1f, explosionPosition, 10f);
    }
    private void ApplyExplosionForceToRagdoll(Transform root, float explosionForce, Vector3 explosionPosition, float explosionRadius)
    {
        foreach (Transform child in root)
        {
            if(child.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
                rb.AddExplosionForce(explosionForce, explosionPosition, explosionRadius, 1f, ForceMode.Impulse);
            }
            ApplyExplosionForceToRagdoll(child, explosionForce, explosionPosition, explosionRadius);
        }
    }
}