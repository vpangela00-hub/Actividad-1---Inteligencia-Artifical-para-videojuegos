using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class Fox : MonoBehaviour, IVisible
{
    Sight sight;
    NavMeshAgent agent;
    SteeringMachine machine;

    public EntityType Type => EntityType.Fox;
    public IEnumerable<IVisible> ObjectsOnSight => sight != null ? sight.objectsOnSight : System.Array.Empty<IVisible>();
    public Vector3 CurrentVelocity
    {
        get
        {
            if (agent != null) return agent.velocity;
            if (machine != null) return machine.Velocity;
            return Vector3.zero;
        }
    }

    public Transform GetTransform() => transform;

    void Awake()
    {
        sight = GetComponent<Sight>();
        agent = GetComponent<NavMeshAgent>();
        machine = GetComponent<SteeringMachine>();  
    }
}
