using UnityEngine;
using System.Collections.Generic;

public class Sight : MonoBehaviour
{
    public float radius = 14f;
    public List<IVisible> objectsOnSight = new List<IVisible>();

    IVisible self;

    void Awake()
    {
        self = GetComponentInParent<IVisible>();
    }

    void Update()
    {
        if (self == null) self = GetComponentInParent<IVisible>();

        objectsOnSight.Clear();
        // QueryTriggerInteraction.Collide asegura que detecte colliders marcados como IsTrigger o normales
        Collider[] potentialVisibles = Physics.OverlapSphere(
            transform.position,
            radius,
            Physics.AllLayers,
            QueryTriggerInteraction.Collide
        );

        foreach (var c in potentialVisibles)
        {
            if (c.transform == transform || c.transform.IsChildOf(transform)) continue;

            IVisible visible = c.GetComponentInParent<IVisible>();
            if (visible != null && !objectsOnSight.Contains(visible))
            {
                objectsOnSight.Add(visible);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (self == null) self = GetComponentInParent<IVisible>();
        bool isFox = self != null && self.Type == EntityType.Fox;

        // 1. Círculo de visión en el suelo
        Gizmos.color = isFox ? new Color(1f, 0.35f, 0f, 0.7f) : new Color(0f, 0.9f, 1f, 0.45f);
        DrawCircle(transform.position + Vector3.up * 0.1f, radius, 44);

        if (!Application.isPlaying || objectsOnSight == null) return;

        Vector3 eyePos = transform.position + Vector3.up * 0.6f;

        foreach (var visible in objectsOnSight)
        {
            if (visible == null || visible.GetTransform() == null) continue;
            Vector3 targetPos = visible.GetTransform().position + Vector3.up * 0.6f;

            // Zorro viendo a un Conejo -> Línea Roja
            if (isFox && visible.Type == EntityType.Rabbit)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(eyePos, targetPos);
            }
            // Conejo viendo al Zorro -> Línea Amarilla
            else if (!isFox && visible.Type == EntityType.Fox)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(eyePos, targetPos);
            }
        }
    }

    void DrawCircle(Vector3 center, float r, int segments)
    {
        float step = 360f / segments;
        Vector3 prev = center + new Vector3(r, 0f, 0f);
        for (int i = 1; i <= segments; i++)
        {
            float rad = i * step * Mathf.Deg2Rad;
            Vector3 next = center + new Vector3(Mathf.Cos(rad) * r, 0f, Mathf.Sin(rad) * r);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}
