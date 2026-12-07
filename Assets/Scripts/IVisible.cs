using System.Collections.Generic;
using UnityEngine;

public interface IVisible
{
    EntityType Type { get; }
    IEnumerable<IVisible> ObjectsOnSight { get; }
    Vector3 CurrentVelocity { get; }
    Transform GetTransform();
}
