using UnityEngine;
using UnityEngine.AI;

public class SeekBurrowBehaviour : BaseSteeringBehaviour
{
    public Transform burrowTarget;
    public float slowingRadius = 2.5f;
    public string rabbitAgentName = "Rabbit";

    NavMeshPath navPath;
    NavMeshQueryFilter queryFilter;
    WanderBehaviour wander;

    // para saber si están "todos juntos"
    Rabbit[] allRabbits = new Rabbit[0];
    float nextRefreshTime;

    protected override void Awake()
    {
        base.Awake();
        wander = GetComponent<WanderBehaviour>();
        navPath = new NavMeshPath();

        int agentID = 0;
        int count = NavMesh.GetSettingsCount();
        for (int i = 0; i < count; i++)
        {
            NavMeshBuildSettings settings = NavMesh.GetSettingsByIndex(i);
            if (NavMesh.GetSettingsNameFromID(settings.agentTypeID) == rabbitAgentName)
            {
                agentID = settings.agentTypeID;
                break;
            }
        }

        queryFilter = new NavMeshQueryFilter
        {
            agentTypeID = agentID,
            areaMask = NavMesh.AllAreas
        };

        InvokeRepeating(nameof(UpdatePath), 0f, 0.25f);
    }

    void UpdatePath()
    {
        if (burrowTarget != null && navPath != null)
        {
            NavMesh.CalculatePath(transform.position, burrowTarget.position, queryFilter, navPath);
        }
    }

    // Cuántos conejos hay en la escena además de este
    int CountOtherRabbits()
    {
        if (Time.time >= nextRefreshTime)
        {
            nextRefreshTime = Time.time + 0.5f;
            allRabbits = FindObjectsByType<Rabbit>(FindObjectsSortMode.None);
        }

        int n = 0;
        foreach (Rabbit r in allRabbits)
        {
            if (r != null && r.gameObject.activeInHierarchy && r.transform != transform) n++;
        }
        return n;
    }

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;

        if (burrowTarget == null) return;
        if (self == null) self = GetComponentInParent<IVisible>();
        if (self == null || self.ObjectsOnSight == null) return;

        int nearbyRabbits = 0;
        foreach (IVisible visible in self.ObjectsOnSight)
        {
            if (visible == null) continue;
            if (visible.GetTransform() == transform) continue; // no contarse a sí mismo
            if (visible.Type == EntityType.Rabbit) nearbyRabbits++;
        }

        // Solo van a la madriguera cuando ven a TODOS los demás conejos
        int totalOthers = CountOtherRabbits();
        bool allTogether = totalOthers > 0 && nearbyRabbits >= totalOthers;

        // Si aún no están todos juntos
        if (!allTogether)
        {
            if (wander != null) wander.enabled = true;
            return;
        }

        // En cuanto están todos juntos
        if (wander != null) wander.enabled = false;

        Vector3 waypoint = (navPath != null && navPath.status == NavMeshPathStatus.PathComplete && navPath.corners.Length > 1)
            ? navPath.corners[1]
            : burrowTarget.position;

        Vector3 toWaypoint = waypoint - transform.position;
        toWaypoint.y = 0f;
        float distToBurrow = Vector3.Distance(transform.position, burrowTarget.position);

        if (toWaypoint.sqrMagnitude > 0.001f)
        {
            desiredDirection = toWaypoint.normalized;
            normalizedWeight = distToBurrow < slowingRadius ? Mathf.Clamp01(distToBurrow / slowingRadius) : 1f;
        }
    }
}