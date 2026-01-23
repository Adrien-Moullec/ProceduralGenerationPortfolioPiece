using UnityEngine;
using UnityEditor;
using GenFuncs = MeshGeneration.BaseGenerationFunctions;
using System.Collections.Generic;

namespace MeshGeneration
{
    /// <summary>
    /// This script is unused, it is used for generating circle faces
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class CylindricalGeneration : MonoBehaviour
    {
        private Vector3 centrePoint = new Vector3();
        private List<Vector3> testPoints = new List<Vector3>();
        private List<Vector3> testPoints2 = new List<Vector3>();

        [HideInInspector, UnityEngine.Range(3,100)] public int circlePointNum = 10;
        [HideInInspector, UnityEngine.Range(0f,100f)] public float radiusMin = 5f;
        [HideInInspector, UnityEngine.Range(0f,100f)] public float radiusMax = 10f;
        [HideInInspector, UnityEngine.Range(1,100)] public int numOfVariations = 5;

        /// <summary>
        /// This creates 2 sets of points to start a cylinder.
        /// </summary>
        public void GenerateFlatPolygonMesh()
        {
            testPoints = GenFuncs.PointsFunc.GetPolygonPoints(circlePointNum, centrePoint, radiusMin, radiusMax, numOfVariations);
            testPoints2 = GenFuncs.PointsFunc.GetPolygonPoints(circlePointNum/2, centrePoint + (Vector3.up * 10), radiusMin, radiusMax, numOfVariations);
            GetComponent<MeshFilter>().mesh = GenFuncs.MeshFunc.GeneratePolygonMeshFromCentrePoint(testPoints, Vector3.zero);
        }

        //Unfinished cylinder function.
        public void GenerateCylinderSegment(List<Vector3> pts1, List<Vector3> pts2)
        {
            int biggerListCount = Mathf.Max(pts1.Count, pts2.Count);
            for (int i = 0, j = 0, count = 0; i < pts1.Count && j < pts2.Count; count++)
            {
                
            }
        }
        
        public List<Vector3> ReorderPointsAroundAxis()
        {
            return null;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawCube(testPoints[0], Vector3.one);
            Gizmos.DrawCube(testPoints2[0], Vector3.one);
            Gizmos.color = Color.blue;
            foreach (Vector3 p in testPoints.GetRange(1,testPoints.Count-1))
                Gizmos.DrawCube(p, Vector3.one);
            foreach (Vector3 p in testPoints2.GetRange(1,testPoints2.Count-1))
                Gizmos.DrawCube(p, Vector3.one);
        }
    }
    #region Editor
    [CustomEditor(typeof(CylindricalGeneration))]
    public class CylindricalGenerationEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            CylindricalGeneration CylinderGen = (CylindricalGeneration)target;
            DrawDefaultInspector();

            GUILayout.BeginHorizontal();
            GUILayout.Label("Circle points");
            CylinderGen.circlePointNum = EditorGUILayout.IntSlider(CylinderGen.circlePointNum, 3, 100);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Radius Min");
            CylinderGen.radiusMin = EditorGUILayout.Slider(CylinderGen.radiusMin, 0, 100);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Radius Max");
            CylinderGen.radiusMax = EditorGUILayout.Slider(CylinderGen.radiusMax, 0, 100);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Lerp Segments");
            CylinderGen.numOfVariations = EditorGUILayout.IntSlider(CylinderGen.numOfVariations, 1, 100);
            GUILayout.EndHorizontal();
            if (CylinderGen.radiusMin > CylinderGen.radiusMax) CylinderGen.radiusMin = CylinderGen.radiusMax;

            if (GUILayout.Button("Get Points"))
                CylinderGen.GenerateFlatPolygonMesh();
        }
    }
    #endregion
}