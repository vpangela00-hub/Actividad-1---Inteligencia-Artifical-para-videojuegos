using UnityEngine;

public class EvadeBehaviour : BaseSteeringBehaviour
{
    public EntityType threatType = EntityType.Fox;
    public float evasionDistance = 12f;

    FlockingBehaviour flocking;
    WanderBehaviour wander;

    protected override void Awake()
    {
        base.Awake();
        flocking = GetComponent<FlockingBehaviour>();
        wander = GetComponent<WanderBehaviour>();
    }

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;

        if (self == null) self = GetComponentInParent<IVisible>();
        if (self == null || self.ObjectsOnSight == null || machine == null) return;

        bool threatDetected = false;

        foreach (IVisible visible in self.ObjectsOnSight)
        {
            if (visible == null || visible.Type != threatType) continue;

            Transform threatTransform = visible.GetTransform();
            if (threatTransform == null) continue;

            Vector3 toThreat = threatTransform.position - transform.position;
            toThreat.y = 0f;
            float distance = toThreat.magnitude;

            if (distance > evasionDistance) continue;

            threatDetected = true;

            // Predecimos ligeramente hacia dónde corre el zorro para esquivarlo en ángulo
            float predictionTime = Mathf.Clamp(distance / Mathf.Max(machine.maxSpeed, 0.1f), 0f, 0.6f);
            Vector3 predictedPos = threatTransform.position + visible.CurrentVelocity * predictionTime;

            Vector3 fleeDir = transform.position - predictedPos;
            fleeDir.y = 0f;

            if (fleeDir.sqrMagnitude > 0.001f)
            {
                float urgency = Mathf.Clamp01(1.2f - (distance / evasionDistance));
                desiredDirection += fleeDir.normalized * urgency;
                normalizedWeight = Mathf.Max(normalizedWeight, urgency);
            }
        }

        // Si hay peligro: apagamos Flocking y Wander para que huya sin frenarse
        if (threatDetected)
        {
            if (flocking != null) flocking.enabled = false;
            if (wander != null) wander.enabled = false;

            if (desiredDirection.sqrMagnitude > 0.001f)
            {
                desiredDirection.Normalize();
                normalizedWeight = 1f;
            }
        }
        else
        {
            // Si ya escapó del peligro: restauramos Flocking
            if (flocking != null) flocking.enabled = true;
        }
    }
}
