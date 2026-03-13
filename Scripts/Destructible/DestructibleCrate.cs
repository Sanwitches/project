using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class DestructibleCrate : MonoBehaviour
{
    public static event EventHandler OnAnyDestroyed;
    private GridPosition gridPosition;

    [SerializeField] private Transform crateDestroyedPrefab;
    private void Start()
    {
        gridPosition = LevelGrid.Instance.LG_GetGridPosition(transform.position);
    }
    public void DestroyCrate()
    {
        Transform crateDestroyedTransform = Instantiate(crateDestroyedPrefab, transform.position, transform.rotation);
        ApplyExplosionForceToChildren(crateDestroyedTransform, 150f, transform.position, 100f);
        Destroy(gameObject);
        OnAnyDestroyed?.Invoke(this, EventArgs.Empty);
    }
    public GridPosition GetGridPosition()
    {
        return gridPosition;
    }
    private void ApplyExplosionForceToChildren(Transform root, float explosionForce, Vector3 explosionPosition, float explosionRadius)
    {
        foreach (Transform child in root)
        {
            if(child.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.AddExplosionForce(explosionForce, explosionPosition, explosionRadius);
            }
        }
    }
}
