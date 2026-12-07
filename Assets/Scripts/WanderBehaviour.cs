using UnityEngine;

public class WanderBehaviour : BaseSteeringBehaviour
{
    public float wanderRadius = 5f;
    public float changeInterval = 2.5f;

    Vector3 wanderTarget;
    float timer;

    void Start()
    {
        PickNewTarget();
        timer = Random.Range(0f, changeInterval);
    }

    void PickNewTarget()
    {
        Vector2 circle = Random.insideUnitCircle.normalized * wanderRadius;
        Vector3 forward = (machine != null && machine.Velocity.sqrMagnitude > 0.01f)
            ? machine.Velocity.normalized
            : transform.forward;

        wanderTarget = transform.position + forward * wanderRadius + new Vector3(circle.x, 0f, circle.y) * 0.6f;
    }

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;

        timer -= Time.deltaTime;
        Vector3 toTarget = wanderTarget - transform.position;
        toTarget.y = 0f;

        if (timer <= 0f || toTarget.magnitude < 1.2f)
        {
            PickNewTarget();
            timer = changeInterval;
            toTarget = wanderTarget - transform.position;
            toTarget.y = 0f;
        }

        if (toTarget.sqrMagnitude > 0.01f)
        {
            desiredDirection = toTarget.normalized;
            normalizedWeight = 0.5f;
        }
    }
}
