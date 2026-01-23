using System;
using UnityEngine;

/// <summary>
/// SplinePoint contains all the necessary information for generating objects and mesh on a spline: spaced out points and the 3 main directions according to the direction of the path.
/// </summary>
[Serializable]
public struct SplinePoint
{
    public Vector3 point;
    public Vector3 direction;
    public Vector3 normal;
    public Vector3 left;

    public SplinePoint(Vector3 point, Vector3 direction, Vector3 normal, Vector3 left) {
        this.point = point;
        this.direction = direction;
        this.normal = normal;
        this.left = left;
    }
    internal Vector3 GetSidePoint(float outer)
    {
        return point + (left * outer);
    }
}