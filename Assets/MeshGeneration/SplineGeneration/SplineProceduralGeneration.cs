using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using UnityEditor;

/// <summary>
/// This is the main class for spline generation and is in charge of calculating spline points.
/// </summary>
public abstract class SplineProceduralGeneration : MonoBehaviour
{
    [Header("Spline")]
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] private float spacing = 1f;
    [HideInInspector] public List<SplinePoint> splinePoints;
    [SerializeField] public bool isCircuit = false;

    [Space]
    [Header("Gizmos")]
    [SerializeField] private bool drawGizmos = true;
    [SerializeField] private float cubeSize = 1f;
    [SerializeField] private float vectorSize = 1f;


    public void Generate()
    {
        splinePoints = GetEvenPoints();
    }

    //Draw the spline points
    void OnDrawGizmos()
    {
        if (drawGizmos)
        {
            Gizmos.color = Color.green;
            foreach (var p in splinePoints)
                Gizmos.DrawCube(p.point, Vector3.one * cubeSize);
            Gizmos.color = Color.red;
            foreach (var p in splinePoints)
                Gizmos.DrawCube(p.point + p.direction * vectorSize, Vector3.one * cubeSize);
            Gizmos.color = Color.blue;
            foreach (var p in splinePoints)
                Gizmos.DrawCube(p.point + p.normal * vectorSize, Vector3.one * cubeSize);
            Gizmos.color = Color.yellow;
            foreach (var p in splinePoints)
                Gizmos.DrawCube(p.point + p.left * vectorSize, Vector3.one * cubeSize);
        }
        DrawCustomGizmos();
    }

    //Allows child classes to draw their own gizmos
    public virtual void DrawCustomGizmos() {}

    public abstract void GenerateTrack();

    //Evaluate the spline to get a list of points to be used in procedural generation
    public virtual List<SplinePoint> GetEvenPoints()
    {
        List<SplinePoint> points = new List<SplinePoint>();

        if (splineContainer == null || spacing <= 0f)
            return new List<SplinePoint>();

        Spline spline = splineContainer.Spline;
        Matrix4x4 localToWorld = splineContainer.transform.localToWorldMatrix;
        float splineLength = SplineUtility.CalculateLength(spline, localToWorld);
        float t1;
        float t2;
        SplinePoint p;
        Vector3 localPos;
        Vector3 worldPos;

        t1 = SplineUtility.GetNormalizedInterpolation(
            spline,
            0,
            PathIndexUnit.Distance
        );

        //Get an even spacing of spline points
        for (float distance = spacing; distance < splineLength; distance += spacing)
        {
            t2 = SplineUtility.GetNormalizedInterpolation(
                spline,
                distance,
                PathIndexUnit.Distance
            );

            localPos = SplineUtility.EvaluatePosition(spline, t1);
            worldPos = localToWorld.MultiplyPoint3x4(localPos);
            p.point = worldPos;

            localPos = SplineUtility.EvaluatePosition(spline, t2);
            worldPos = localToWorld.MultiplyPoint3x4(localPos);
            p.direction = (worldPos - p.point).normalized;
            p.normal = Vector3.up;
            p.left = Vector3.Cross(p.direction, p.normal);

            points.Add(p);
            t1 = t2;
        }

        return points;
    }
}
