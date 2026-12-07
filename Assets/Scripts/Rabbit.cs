using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Sight))]
public class Rabbit : MonoBehaviour, IVisible
{
    Sight sight;
    SteeringMachine machine;

    public EntityType Type => EntityType.Rabbit;
    public IEnumerable<IVisible> ObjectsOnSight => sight != null ? sight.objectsOnSight : System.Array.Empty<IVisible>();
    public Vector3 CurrentVelocity => machine != null ? machine.Velocity : Vector3.zero;
    public Transform GetTransform() => transform;

    void Awake()
    {
        sight = GetComponent<Sight>();
        machine = GetComponent<SteeringMachine>();
    }
}
