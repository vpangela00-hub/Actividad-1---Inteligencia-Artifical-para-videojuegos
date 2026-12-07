using UnityEngine;

public abstract class BaseSteeringBehaviour : MonoBehaviour
{
    [Range(0f, 5f)]
    public float baseWeight = 1f;

    protected IVisible self;
    protected SteeringMachine machine;

    protected virtual void Awake()
    {
        self = GetComponent<IVisible>();
        machine = GetComponent<SteeringMachine>();
    }

    public abstract void Execute(out Vector3 desiredDirection, out float normalizedWeight);
}
