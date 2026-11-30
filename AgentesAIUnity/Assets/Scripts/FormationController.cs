using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class FormationController : MonoBehaviour
{   
    [SerializeField] private FormationType formationType = FormationType.Double;
    
    //TODO: Convertir a diccionario si hubiera mas formaciones
    [SerializeField] private Transform linePoint;
    [SerializeField] private Transform doublePoint;

    private NavMeshAgent agent;
    private Animator animator;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    
    private void Update()
    {
        agent?.SetDestination(GetFormationPoint().position);

        animator.SetFloat("speed", agent.velocity.magnitude);

        ChangeFormation();
    }

    private Transform GetFormationPoint()
    {
        return (formationType == FormationType.Line) ? linePoint : doublePoint;
    }

    private void ChangeFormation()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            formationType = FormationType.Line;
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            formationType = FormationType.Double;
        }
    }
}
