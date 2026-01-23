using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Unity.Collections;
using System.Linq;
using System;
using GenFuncs = MeshGeneration.BaseGenerationFunctions;

namespace MeshGeneration
{

    /// <summary>
    /// This is mesh generation based on research I have done on QuickHull, a shrink-wrap technique for generating meshes.
    /// Steps:
    /// 1) Find 2 far apart points
    /// 2) Find 3rd point farthest from the line
    /// 3) Find 4th point farthest from the plane of 1,2,3 points. This creates a tetrahedron. Make sure normals point out.
    /// 
    /// 4) For each face, assign point set where each point is outside face (points on positive side of face).
    /// 5) Select any face with outside point set, and pick farthest point from face.
    /// 6) Find every face that faces the point (dot product, maybe with tolerance).
    /// 7) Find horizon edges (Edges of the visible faces that form a circle) in order.
    /// 8) Remove faces and add faces where each horizon edge connects to a point.
    /// 9) Repeat from step 4 until no more point sets on any faces exist.
    /// 
    /// </summary>

    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class QuickHullMeshGenerator : MonoBehaviour
    {
        [Tooltip("Input points to build a convex hull around.")]
        [SerializeField] List<Vector3> inputPoints = new List<Vector3>();
        [HideInInspector] public List<Vector3> quickHullPoints;
        [HideInInspector, Range(0f, 1f)] public float dotProductTolerance = 0;
        [HideInInspector] public int GeneratedPointsNum = 10;
        [HideInInspector] public int GenerateSize = 10;
        #region Start
        public void GenerateMeshFromInputPoints()
        {
            if (inputPoints.Count < 4)
            {
                Debug.LogError("QuickHull can't work without 4 points.");
                return;
            }

            GenerateConvexHull(new List<Vector3>(inputPoints));
        }
        public void GenerateMeshFromPoints(List<Vector3> points)
        {
            GenerateConvexHull(points);
        }

        void GenerateConvexHull(List<Vector3> points)
        {
            quickHullPoints = points;
            List<Tri> tetrahedronTris = GetTetrahedron(quickHullPoints);
            GetComponent<MeshFilter>().mesh = GenFuncs.MeshFunc.TrisToMesh(tetrahedronTris);
            List<Tri> quickHullTris = QuickHull(new NativeArray<Tri>(tetrahedronTris.ToArray(), Allocator.Persistent));
            GetComponent<MeshFilter>().mesh = GenFuncs.MeshFunc.TrisToMesh(quickHullTris);
        }
        #endregion

        #region Quick Hull
        List<Tri> QuickHull(NativeArray<Tri> initialTris)
        {
            /// <summary> QuickHulling steps
            /// 4) For each face, assign point set where each point is outside face (points on positive side of face).
            /// 5) Select any face with outside point set, and pick farthest point from face.
            /// 6) Find every face that faces the point (dot product, maybe with tolerance).
            /// 7) Find horizon edges (Edges of the visible faces that form a circle).
            /// 8) Remove faces and add faces where each horizon edge connects to a point.
            /// 9) Repeat from step 4 until no more point sets on any faces exist.
            /// <summary>

            ///Fmax​=2V−4 Where F = triangles and V = verts
            if (quickHullPoints.Count == 0 || initialTris.Length > (2*GeneratedPointsNum)-4) return initialTris.ToList();

            Vector3 furthestP;
            foreach (Tri face in initialTris)
            {
                //4 & 5 - Find face with point set, then find the furthest point
                List<Vector3> pointSet = GetPointSet(face, quickHullPoints, dotProductTolerance, out furthestP);
                if (pointSet.Count == 0) continue;
                quickHullPoints.Remove(furthestP);

                //6 - Get facing faces
                List<int> facingTris = new List<int>();
                for (int tri = 0; tri < initialTris.Length; tri++)
                    if (Vector3.Dot(initialTris[tri].normal, (furthestP - initialTris[tri].average).normalized) > dotProductTolerance)
                        facingTris.Add(tri);

                //7 - Get Horizon Edges
                List<HorizonEdge> horizonEdges = new List<HorizonEdge>();
                for (int tri = 0; tri < initialTris.Length; tri++)
                {
                    if (facingTris.Contains(tri)) continue;

                    foreach (int faceTri in facingTris)
                    {
                        if (GenFuncs.TriFunc.HasCommonSide(initialTris[tri], initialTris[faceTri], out HorizonEdge horizonEdge))
                        {
                            horizonEdge.edgeHolder = tri;
                            horizonEdges.Add(horizonEdge);
                        }
                    }
                }

                //8 - Make new list without facing faces
                NativeArray<Tri> newTris = new NativeArray<Tri>(initialTris.Length - facingTris.Count + horizonEdges.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
                int triId = 0;
                for (int triLoopItem = 0; triLoopItem < initialTris.Length; triLoopItem++)
                {
                    if (facingTris.Contains(triLoopItem)) continue;
                    newTris[triId++] = initialTris[triLoopItem];
                }
                //8.5 - Add new faces based on horizon edges
                foreach (HorizonEdge edge in horizonEdges)
                    newTris[triId++] = new Tri(edge.point1, edge.point2, furthestP);

                //9 - New QuickHull iteration
                initialTris.Dispose();
                GetComponent<MeshFilter>().mesh = GenFuncs.MeshFunc.TrisToMesh(newTris.ToList());
                return QuickHull(newTris);
            }
            return initialTris.ToList();
        }

        List<Tri> GetTetrahedron(List<Vector3> points)
        {
            Vector3 minP = points[0],
            maxP = points[0],
            lineP = points[0],
            planeP = points[0];
            foreach (Vector3 p in points)
            {
                if (p.x < minP.x) minP = p;
                if (p.x > maxP.x) maxP = p;
            }

            float biggestDist = 0;
            foreach (Vector3 p in points)
            {
                if (p != minP && p != maxP)
                {
                    float dist = DistanceToLine(p, minP, maxP);
                    if (dist > biggestDist)
                    {
                        biggestDist = dist;
                        lineP = p;
                    }
                }
            }
            biggestDist = 0;
            foreach (Vector3 p in points)
            {
                if (p != minP && p != maxP && p != lineP)
                {
                    float dist = DistanceToPlane(p, minP, maxP, lineP);
                    if (dist > biggestDist)
                    {
                        biggestDist = dist;
                        planeP = p;
                    }
                }
            }
            quickHullPoints.Remove(minP);
            quickHullPoints.Remove(maxP);
            quickHullPoints.Remove(lineP);
            quickHullPoints.Remove(planeP);
            return new List<Tri>() {
                new (minP,lineP,maxP),
                new (planeP,minP,maxP),
                new (maxP,lineP,planeP),
                new (lineP,minP,planeP)
            };
        }
        #endregion

        #region Point Manipulation
        public static List<Vector3> GetPointSet(Tri face, List<Vector3> pointCloud, float tolerance, out Vector3 furthest)
        {
            List<Vector3> points = new List<Vector3>();
            Vector3 furthestP = pointCloud[0];
            float dist;
            float largestDist = 0;
            foreach (Vector3 p in pointCloud)
            {
                dist = DistanceToPlane(p, face);
                if (dist <= 0.01f) continue;

                points.Add(p);
                if (dist > largestDist)
                {
                    largestDist = dist;
                    furthestP = p;
                }
            }
            furthest = furthestP;
            return points.Where(x => Vector3.Dot(face.normal, (furthestP - face.average).normalized) > tolerance).ToList();
        }

        #endregion

        #region Distances
        public static float DistanceToLine(Vector3 point, Vector3 linePoint1, Vector3 linePoint2)
        {
            if (linePoint1 == linePoint2)
                return Vector3.Distance(linePoint1, point);

            //Line data
            Vector3 lineDir = linePoint2 - linePoint1;

            //Return 0->1 point along line that the external point's closest to
            float t = Vector3.Dot(point - linePoint1, lineDir) / lineDir.sqrMagnitude;
            t = Mathf.Clamp01(t);

            return Vector3.Distance(linePoint1 + t * lineDir, point);
        }

        // Cross product right hand rule: normal = direction of thumb when BA is index and CA is middle finger.
        // Clockwise = normal pointing away
        // Can be negative.
        public static float DistanceToPlane(Vector3 point, Vector3 planeA, Vector3 planeB, Vector3 planeC) => DistanceToPlane(point, new Tri(planeA, planeB, planeC));
        public static float DistanceToPlane(Vector3 point, Tri face) => Vector3.Dot(face.normal, point - face.a);
        #endregion
    }

    #region Editor
    [CustomEditor(typeof(QuickHullMeshGenerator))]
    public class QuickHullMeshGeneratorEditor : Editor
    {

        public override void OnInspectorGUI()
        {
            QuickHullMeshGenerator Hull = (QuickHullMeshGenerator)target;
            DrawDefaultInspector();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Dot Product Tolerance");
            Hull.dotProductTolerance = EditorGUILayout.Slider(Hull.dotProductTolerance,0,1);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Point Amount");
            Hull.GeneratedPointsNum = EditorGUILayout.IntSlider(Hull.GeneratedPointsNum, 4, 100);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Mesh Size");
            Hull.GenerateSize = EditorGUILayout.IntSlider(Hull.GenerateSize, 4, 100);
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Generate geometry off input points"))
                Hull.GenerateMeshFromInputPoints();
            if (GUILayout.Button("Generate points in cube"))
                Hull.GenerateMeshFromPoints(GenFuncs.PointsFunc.GenerateInCubeArea(Hull.GeneratedPointsNum,Vector3.zero,Hull.GenerateSize));
            if (GUILayout.Button("Generate points in sphere"))
                Hull.GenerateMeshFromPoints(GenFuncs.PointsFunc.GenerateInSphereArea(Hull.GeneratedPointsNum,Vector3.zero,Hull.GenerateSize));
        }
    }
    #endregion
}