using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

namespace MeshGeneration
{
    public class TerrainMeshGeneration : MonoBehaviour
    {
        #region Player Settings
        [SerializeField] GameObject player;
        [SerializeField] float LODDistance;
        #endregion

        #region Terrain Settings
        [Space]
        [Header("Terrain Chunks")]
        [SerializeField] Renderer baseMeshObject;
        [SerializeField] int chunkLength = 20;
        [SerializeField, Range(0.1f, 2f)] float vertexDensity = 1;
        [SerializeField, Range(0, 100f)] float heightMultiplier = 2f;
        private float height {get => heightMultiplier;}

        [Space]
        [Header("Noise Options")]
        [SerializeField] private bool doRandomVertexDisplacement = false;
        [SerializeField] Vector2 vertDisplacement;
        [SerializeField] NoiseTextureSamples noiseSamples;

        [Space]
        [Header("Textures and Colours")]
        //[SerializeField] private Gradient colorHeight;

        private MeshFilter meshFilter;
        private Material mat;
        #endregion

        public void Start()
        {
            GenerateTerrain(Vector2Int.zero);
        }

        void GenerateTerrain(Vector2Int coordinate)
        {
            if (!chunks.ContainsKey(coordinate)) chunks.Add(coordinate, Instantiate(baseMeshObject));
            mat = chunks[coordinate].material;
            meshFilter = chunks[coordinate].GetComponent<MeshFilter>();
            meshFilter.mesh = CreateHillLerpMesh(chunkLength, vertexDensity, height, noiseSamples, vertDisplacement, doRandomVertexDisplacement);
        }

        public static Mesh CreateHillLerpMesh(int length, float density, float height, NoiseTextureSamples noise, Vector2 displacement, bool displace = false)
        {
            int lengthNum = Mathf.Max(1, Mathf.FloorToInt(length * density * 0.01f));
            int depthNum = Mathf.Max(1, Mathf.FloorToInt(length * density * 0.01f));

            float lengthIntvl = length / lengthNum;
            float depthIntvl = length / depthNum;

            //All the points of the terrain based on width/depth and scaled to requirements.
            Vector3[] vertices = new Vector3[(lengthNum + 1) * (depthNum + 1)];
            Color[] colors = new Color[vertices.Length];
            Vector2[] uvs = new Vector2[vertices.Length];

            //Set Verts/colors/uvs based on Perlin noise
            for (int d = 0, item = 0; d <= depthNum; d++)
            {
                float z = ((float)d * lengthIntvl) / 50;
                for (int l = 0; l <= lengthNum; l++, item++)
                {
                    float x = ((float)l * lengthIntvl) / 50;
                    float y = noise.SampleNoiseList(x,z);
                    Vector2 randDisplace = Vector2.zero;
                    if (displace) randDisplace = new Vector2(Random.Range(-displacement.x, displacement.x), Random.Range(-displacement.y, displacement.y));
                    vertices[item] = new Vector3((l * lengthIntvl) + randDisplace.x, y * height, (d * depthIntvl) + randDisplace.y);
                    colors[item] = Color.white;
                    uvs[item] = new Vector2((float)x / lengthNum, (float)z / depthNum);
                }
            }

            //z/x are dimensions, v = next vertice, t = tri number
            int[] triangles = new int[lengthNum * depthNum * 6];
            for (int z = 0, tri = 0, vert = 0; z < depthNum; z++, vert++)
            {
                for (int x = 0; x < lengthNum; x++, tri += 6, vert++)
                {
                    triangles[tri] = vert;
                    triangles[tri + 1] = vert + lengthNum + 1;
                    triangles[tri + 2] = vert + 1;

                    triangles[tri + 3] = vert + 1;
                    triangles[tri + 4] = vert + lengthNum + 1;
                    triangles[tri + 5] = vert + lengthNum + 2;
                }
            }

            //Set up Mesh
            Mesh mesh = new Mesh();
            mesh.Clear();
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.colors = colors;
            mesh.uv = uvs;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mesh.Optimize();
            return mesh;
        }

        public Vector2Int CurrentChunkLocation()
        {
            return Vector2Int.zero; 
        }
    }

    [CustomEditor(typeof(TerrainMeshGeneration))]
    public class TerrainMeshGeneratorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            TerrainMeshGeneration terrain = (TerrainMeshGeneration)target;
            if (GUILayout.Button("Generate terrain"))
            {
                terrain.Start();
            }
            DrawDefaultInspector();
        }
    }
}