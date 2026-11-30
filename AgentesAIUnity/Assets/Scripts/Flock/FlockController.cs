using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator))]
public class FlockController : MonoBehaviour
{
    private FlockManager manager;
    private Animator animator;

    private Vector3 randomDirection;
    private float nextRandomCalculationTime;

    private void Awake()
    {
        manager = GetComponentInParent<FlockManager>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        FlockMove();
    }

    private void FlockMove()
    {
        Vector3 direction = CalculateFlocking();
        direction.y = 0;


        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(direction),
            manager.rotationSpeed * Time.deltaTime
        );

        transform.position += transform.forward * manager.speed * Time.deltaTime;

        animator.SetFloat("speed", manager.speed);
    }

    private Vector3 CalculateFlocking()
    {
        //Si esta muy lejos del sarcofago, regresa.
        Vector3 toHive = manager.transform.position - transform.position;
        toHive.y = 0;

        if (toHive.magnitude > manager.flockRadius)
        {
            return toHive.normalized;
        }

        //Si no, se mueve con sintonia junto a los otros esqueletos:
        List<FlockController> neighbours = GetNeighbours();

        Vector3 separation = CalculateSeparation(neighbours);
        Vector3 alignment = CalculateAlignment(neighbours);
        Vector3 cohesion = CalculateCohesion(neighbours);

        // Devuelve la direccion obtenida
        return transform.forward
             + separation.normalized * manager.separationWeight
             + alignment.normalized * manager.alignmentWeight
             + cohesion.normalized * manager.cohesionWeight
             + CalculateRandomDir() * manager.randomWeight;
    }

    private List<FlockController> GetNeighbours()
    {
        List<FlockController> neighbours = new List<FlockController>();

        foreach (FlockController skeleton in manager.skeletons)
        {
            if (skeleton == this) continue;

            float distance = Vector3.Distance(transform.position, skeleton.transform.position);

            if (distance <= manager.neighbourDistance)
            {
                neighbours.Add(skeleton);
            }
        }

        return neighbours;
    }

    private Vector3 CalculateSeparation(List<FlockController> neighbours)
    {
        Vector3 direction = Vector3.zero;

        foreach (FlockController skeleton in neighbours)
        {
            float distance = Vector3.Distance(transform.position, skeleton.transform.position);

            if (distance < manager.separationDistance)
            {
                direction += transform.position - skeleton.transform.position;
            }
        }

        return direction.normalized;
    }

    private Vector3 CalculateAlignment(List<FlockController> neighbours)
    {
        Vector3 direction = Vector3.zero;

        foreach (FlockController skeleton in neighbours)
        {
            direction += skeleton.transform.forward;
        }

        return direction.normalized;
    }

    private Vector3 CalculateCohesion(List<FlockController> neighbours)
    {
        if (neighbours.Count == 0) return Vector3.zero;

        Vector3 center = Vector3.zero;

        foreach (FlockController skeleton in neighbours)
        {
            center += skeleton.transform.position;
        }

        center /= neighbours.Count;

        return (center - transform.position).normalized;
    }

    private Vector3 CalculateRandomDir()
    {
        if (Time.time >= nextRandomCalculationTime)
        {
            randomDirection = Random.insideUnitSphere;
            randomDirection.y = 0;
            randomDirection.Normalize();

            nextRandomCalculationTime = Time.time + Random.Range(1f, 3f);
        }

        return randomDirection;
    }
}
