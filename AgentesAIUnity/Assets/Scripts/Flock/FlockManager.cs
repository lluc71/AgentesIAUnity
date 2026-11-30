using UnityEngine;

public class FlockManager : MonoBehaviour
{
    public FlockController[] skeletons;

    [Header("Movement")]
    public float speed = 2f;
    public float rotationSpeed = 4f;

    [Header("Distances")]
    public float neighbourDistance = 2f;
    public float separationDistance = 1f;
    public float flockRadius = 6f;

    [Header("Weights")]
    public float separationWeight = 3f;
    public float alignmentWeight = 2f;
    public float cohesionWeight = 1f;
    public float randomWeight = 2f;
    public float hiveWeight = 3f;

    private void Awake()
    {
        skeletons = GetComponentsInChildren<FlockController>();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, flockRadius);
    }

}
