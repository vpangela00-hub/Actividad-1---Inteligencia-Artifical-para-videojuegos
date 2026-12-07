using UnityEngine;

public class ObstacleAvoidanceBehaviour : BaseSteeringBehaviour
{
    public float feelerLenght = 2.5f;
    public float feelerAngle = 35f;

    public override void Execute(out Vector3 desiredDirection, out float normalizedWeight)
    {
        desiredDirection = Vector3.zero;
        normalizedWeight = 0f;

        Vector3[] feelers =
        {
            transform.forward,
            Quaternion.Euler(0f, -feelerAngle, 0f) * transform.forward,
            Quaternion.Euler(0f, feelerAngle, 0f) * transform.forward,
        };

        Vector3 origin = transform.position + Vector3.up * 0.5f;
        for (int i = 0; i < feelers.Length; i++)
        {
            if ( Physics.Raycast(origin, feelers[i], out RaycastHit hit, feelerLenght))
            {
                //ignoramos otros conejos, zorros o la madriguera
                if ( hit.collider.GetComponent<IVisible>() == null)
                {
                    desiredDirection += hit.normal;
                    normalizedWeight = 1f;
                }
            }
        }

        if (desiredDirection.sqrMagnitude > 0.001f)
        {
            desiredDirection.Normalize();
        }
    }
}
