using UnityEngine;
using UnityEngine.AI;

public class ChaseBehaviour : BaseSteeringBehaviour
{
    public EntityType preyType = EntityType.Rabbit;
    public string foxAgentName = "Fox";

    NavMeshPath navPath;
    NavMeshQueryFilter queryFilter;
    Transform currentPrey;
    WanderBehaviour wander;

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
            if (NavMesh.GetSettingsNameFromID(settings.agentTypeID) == foxAgentName)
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
        if (currentPrey != null && navPath != null)
        {
            NavMesh.CalculatePath(transform.position, currentPrey.position, queryFilter, navPath);
        }
    }

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;
        currentPrey = null;

        if (self == null) self = GetComponentInParent<IVisible>();
        if (self == null || self.ObjectsOnSight == null || machine == null) return;

        IVisible closestPrey = null;
        float closestDist = Mathf.Infinity;

        foreach (IVisible visible in self.ObjectsOnSight)
        {
            if (visible == null || visible.Type != preyType) continue;

            float dist = Vector3.Distance(transform.position, visible.GetTransform().position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closestPrey = visible;
            }
        }

        // Sin conejos a la vista - Patrulla con Wander
        if (closestPrey == null)
        {
            if (wander != null) wander.enabled = true;
            return;
        }

        // Con conejo a la vista - Apaga Wander y persigue con máxima prioridad
        if (wander != null) wander.enabled = false;
        currentPrey = closestPrey.GetTransform();

        Vector3 targetPos;
        // Comprobamos si hay un muro entre el zorro y el conejo
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 toPrey = (currentPrey.position + Vector3.up * 0.5f) - origin;
        bool wallBlocking = Physics.Raycast(origin, toPrey.normalized, out RaycastHit hit, closestDist)
                            && hit.collider.GetComponentInParent<IVisible>() == null;

        if (wallBlocking && navPath != null && navPath.status == NavMeshPathStatus.PathComplete && navPath.corners.Length > 1)
        {
            targetPos = navPath.corners[1];
        }
        else
        {
            // predice hacia dónde corre el conejo
            float predictionTime = Mathf.Clamp(closestDist / Mathf.Max(machine.maxSpeed, 0.1f), 0f, 0.5f);
            targetPos = currentPrey.position + closestPrey.CurrentVelocity * predictionTime;
        }

        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.001f)
        {
            desiredDirection = dir.normalized;
            normalizedWeight = 1f;
        }
    }
}