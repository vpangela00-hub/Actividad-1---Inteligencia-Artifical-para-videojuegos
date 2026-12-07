using UnityEngine;
using System.Collections.Generic;

public class Burrow : MonoBehaviour, IVisible
{
    public EntityType Type => EntityType.Burrow;
    public IEnumerable<IVisible> ObjectsOnSight => System.Array.Empty<IVisible>();
    public Vector3 CurrentVelocity => Vector3.zero;
    public Transform GetTransform() => transform;
}
