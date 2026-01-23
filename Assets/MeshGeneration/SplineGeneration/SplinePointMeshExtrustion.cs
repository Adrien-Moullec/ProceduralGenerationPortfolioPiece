using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using Unity.VisualScripting;

public class SplinePointMeshExtrusion : SplineProceduralGeneration
{
    [Space]
    [Header("Meshes To Generate")]
    [SerializeField]
    private List<SplineMeshValues> splineMeshes = new();

    [SerializeField, HideInInspector]
    private List<List<List<Vector3>>> allMeshEdges = new();

    [Header("Gizmos")]
    [SerializeField] private bool meshPointGizmosOn = true;
    [SerializeField] private float meshPointGizmos = 0.05f;

    void Awake()
    {
        allMeshEdges.Clear();
    }

    /// <summary>
    /// Makes a list of edges based on the user's custom points. These edges are arrayed across the spline ready to be used to create a mesh.
    /// </summary>
    public override void GenerateTrack()
    {
        Generate();
        allMeshEdges.Clear();

        foreach (var meshValues in splineMeshes)
        {
            List<List<Vector3>> meshEdges = new();

            for (int i = 0; i < splinePoints.Count; i++)
            {
                var current = splinePoints[i];
                List<Vector3> transformedPoints = new();

                foreach (var p in meshValues.customPoints)
                {
                    transformedPoints.Add(
                        current.point +
                        current.left * p.x +
                        current.normal * p.y
                    );
                }

                meshEdges.Add(transformedPoints);
            }

            allMeshEdges.Add(meshEdges);
        }
    }

    /// <summary>
    /// Setup to create the bridged meshes across the splined edges.
    /// </summary>
    public void GenerateMesh()
    {
        for (int i = 0; i < splineMeshes.Count; i++)
        {
            var values = splineMeshes[i];
            var meshEdges = allMeshEdges[i];
            if (values.MeshObject == null)
                continue;

            if (!values.MeshObject.TryGetComponent(out MeshFilter mf))
                mf = values.MeshObject.AddComponent<MeshFilter>();
            if (!values.MeshObject.TryGetComponent(out MeshRenderer mr))
                mr = values.MeshObject.AddComponent<MeshRenderer>();

            values.MeshObject.position = Vector3.zero;
            values.MeshObject.localScale = Vector3.one;

            Mesh mesh = BuildBridgedMesh(
                meshEdges,
                isCircuit,
                values.isClosedEdge
            );

            mf.sharedMesh = mesh;
        }
    }

    /// <summary>
    /// Create a mesh that passes through the array of edges across the spline
    /// </summary>
    /// <param name="meshEdges"></param>
    /// <param name="isCircuit"></param>
    /// <param name="isEdgeLooped"></param>
    /// <returns></returns>
    public static Mesh BuildBridgedMesh(List<List<Vector3>> meshEdges, bool isCircuit, bool isEdgeLooped)
    {
        Mesh mesh = new Mesh();
        mesh.name = "Spline Extruded Mesh";

        if (meshEdges == null || meshEdges.Count < 2)
            return mesh;

        int edgeTotal = meshEdges.Count;
        int pointNumberPerEdge = meshEdges[0].Count;

        List<Vector3> vertices = new();
        List<int> triangles = new();
        List<Vector2> uvs = new();

        //Add each vertice and set UV of each tri
        //This for loop design was aided by the use of ChatGPT.
        for (int r = 0; r < edgeTotal; r++)
        {
            float v;
            if (isCircuit) v = (float)r / edgeTotal;
            else v = (float)r / (edgeTotal - 1);

            for (int p = 0; p < pointNumberPerEdge; p++)
            {
                float u;
                if (isEdgeLooped) u = (float)p / pointNumberPerEdge;
                else u = (float)p / (pointNumberPerEdge - 1);

                vertices.Add(meshEdges[r][p]);
                uvs.Add(new Vector2(u, v));
            }
        }


        //Loop through the spline points, then the edge points and create a list of tris
        int splineSegments = isCircuit ? edgeTotal : edgeTotal - 1;
        int edgeSegments = isEdgeLooped ? pointNumberPerEdge : pointNumberPerEdge - 1;
        for (int i = 0; i < splineSegments; i++)
        {
            int nextEdge = (i + 1) % edgeTotal;
            int offsetA = i * pointNumberPerEdge;
            int offsetB = nextEdge * pointNumberPerEdge;
            for (int j = 0; j < edgeSegments; j++)
            {
                int nextPoint = (j + 1) % pointNumberPerEdge;
                int a = offsetA + j;
                int b = offsetA + nextPoint;
                int c = offsetB + j;
                int d = offsetB + nextPoint;
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
                triangles.Add(b);
                triangles.Add(d);
                triangles.Add(c);
            }
        }

        mesh.Clear();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        mesh.Optimize();
        return mesh;
    }

    public override void DrawCustomGizmos()
    {
        if (!meshPointGizmosOn || allMeshEdges == null || allMeshEdges.Count == 0)
            return;

        Gizmos.color = Color.yellow;

        foreach (var meshEdges in allMeshEdges)
        {
            if (meshEdges == null || meshEdges.Count == 0)
                continue;

            var firstEdge = meshEdges[0];

            for (int i = 0; i < firstEdge.Count; i++)
            {
                Gizmos.DrawCube(firstEdge[i], Vector3.one * meshPointGizmos);

                if (i > 0)
                    Gizmos.DrawLine(firstEdge[i - 1], firstEdge[i]);
            }
        }
    }


    void OnValidate()
    {
        if (!Application.isPlaying)
            GenerateTrack();
    }
}


[CustomEditor(typeof(SplinePointMeshExtrusion))]
public class SplinePointMeshExtrusionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var generator = (SplinePointMeshExtrusion)target;

        if (GUILayout.Button("Generate Spline"))
        {
            generator.Generate();
        }

        if (GUILayout.Button("Get Mesh Points"))
        {
            generator.GenerateTrack();
        }

        if (GUILayout.Button("Build Mesh"))
        {
            generator.GenerateMesh();
        }

        DrawDefaultInspector();
    }
}

[System.Serializable]
public struct SplineMeshValues
{
    [Header("Edge Shape")]
    public string shapeName;
    public List<Vector2> customPoints;

    [Header("Target")]
    public Transform MeshObject;

    [Header("Options")]
    public bool isClosedEdge;
}
