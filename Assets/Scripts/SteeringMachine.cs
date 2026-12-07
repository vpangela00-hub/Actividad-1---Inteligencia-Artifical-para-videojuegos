using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class SteeringMachine : MonoBehaviour
{
    public float maxSpeed = 6f;
    public float maxForce = 25f;
    public float rotationSpeed = 720f;

    BaseSteeringBehaviour[] behaviours;
    Vector3 velocity;

    public Vector3 Velocity => velocity;

    private void Awake()
    {
        behaviours = GetComponentsInChildren<BaseSteeringBehaviour>();
    }

    private void Update()
    {
        Vector3 finalDirection = Vector3.zero;

        foreach (var b in behaviours)
        {
            if (!b.enabled) continue;

            b.Execute(out Vector3 desiredDirection, out float weight);
            finalDirection += desiredDirection * (weight * b.baseWeight);
        }

        //Convertir la direcciñn en aceleracion y velocidad
        Vector3 steeringForce = Vector3.ClampMagnitude(finalDirection * maxSpeed - velocity, maxForce);
        velocity = Vector3.ClampMagnitude(velocity + steeringForce * Time.deltaTime, maxSpeed);
        velocity.y = 0f;

        transform.position += velocity * Time.deltaTime;

        if (velocity.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(velocity.normalized);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }
}
