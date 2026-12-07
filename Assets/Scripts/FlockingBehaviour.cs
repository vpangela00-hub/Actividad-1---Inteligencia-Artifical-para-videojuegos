using UnityEngine;

public class FlockingBehaviour : BaseSteeringBehaviour
{
    [Header("Formación en grupo (dentro de Sight)")]
    public float separationRadius = 2.0f;
    public float cohesionStrength = 1.4f;
    public float alignmentStrength = 0.8f;
    public float separationStrength = 2.2f;

    [Header("Búsqueda cuando está solo")]
    public float gatherSearchRadius = 35f;

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;

        if (self == null) self = GetComponentInParent<IVisible>();
        if (self == null || self.ObjectsOnSight == null) return;

        Vector3 centerOfMass = Vector3.zero;
        Vector3 avgVelocity = Vector3.zero;
        Vector3 separation = Vector3.zero;
        int rabbitCount = 0;

        foreach (IVisible visible in self.ObjectsOnSight)
        {
            if (visible == null || visible.Type != EntityType.Rabbit) continue;

            rabbitCount++;
            Vector3 pos = visible.GetTransform().position;
            centerOfMass += pos;
            avgVelocity += visible.CurrentVelocity;

            Vector3 diff = transform.position - pos;
            diff.y = 0f;
            float dist = diff.magnitude;
            if (dist > 0.001f && dist < separationRadius)
            {
                separation += diff.normalized / dist;
            }
        }

        // CASO A: Está solo - Busca al compañero más cercano para reunirse
        if (rabbitCount == 0)
        {
            Rabbit[] allRabbits = FindObjectsByType<Rabbit>(FindObjectsSortMode.None);
            Transform closestFriend = null;
            float closestDist = gatherSearchRadius;

            foreach (Rabbit r in allRabbits)
            {
                if (r == null || r.transform == transform) continue;
                float d = Vector3.Distance(transform.position, r.transform.position);
                if (d < closestDist)
                {
                    closestDist = d;
                    closestFriend = r.transform;
                }
            }

            if (closestFriend != null)
            {
                Vector3 toFriend = closestFriend.position - transform.position;
                toFriend.y = 0f;
                if (toFriend.sqrMagnitude > 0.01f)
                {
                    desiredDirection = toFriend.normalized;
                    normalizedWeight = 1f;
                }
            }
            return;
        }

        // CASO B: Ya está con otros - Mantiene el grupo unido sin chocarse
        centerOfMass /= rabbitCount;
        avgVelocity /= rabbitCount;

        Vector3 cohesionDir = (centerOfMass - transform.position);
        cohesionDir.y = 0f;
        if (cohesionDir.sqrMagnitude > 0.01f) cohesionDir = cohesionDir.normalized * cohesionStrength;

        Vector3 alignDir = avgVelocity.sqrMagnitude > 0.01f ? avgVelocity.normalized * alignmentStrength : Vector3.zero;
        Vector3 sepDir = separation.sqrMagnitude > 0.01f ? separation.normalized * separationStrength : Vector3.zero;

        Vector3 combined = cohesionDir + alignDir + sepDir;
        if (combined.sqrMagnitude > 0.001f)
        {
            desiredDirection = combined.normalized;
            normalizedWeight = 1f;
        }
    }
}