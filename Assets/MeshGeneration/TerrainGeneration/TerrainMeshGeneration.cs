using UnityEngine;
using UnityEditor;

namespace MeshGeneration
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class TerrainMeshGeneration : MonoBehaviour
    {
        [Header("Terrain dimensions")]
        [SerializeField] private float length = 20;
        [SerializeField] private float depth = 20;
        [SerializeField, Range(0.01f, 0.5f)] private float density = 1;
        [SerializeField, Range(0.1f, 100f)] private float heightMult = 2f;
        [SerializeField] private bool randomVertexDisplacement;
        [SerializeField] Vector2 vertDisplace;

        [Header("Noise options")]
        [SerializeField, Range(0.1f, 50f)] private float perlinNoiseScale = 0.5f;

        [Header("Sections")]
        [SerializeField] private Gradient colorHeight;

        [Header("References")]
        private MeshFilter meshFilter;
        private Material mat;

        public void Start()
        {
            mat = GetComponent<Renderer>().material;
            meshFilter = GetComponent<MeshFilter>();
            GenerateTerrain();
        }

        void GenerateTerrain()
        {
            meshFilter.mesh = CreateHillLerpMesh();
            transform.position = new Vector3(-length / 2, 0, -depth / 2);
        }

        Mesh CreateHillLerpMesh()
        {
            int lengthNum = Mathf.Max(1, Mathf.FloorToInt(length * density));
            int depthNum = Mathf.Max(1, Mathf.FloorToInt(depth * density));

            float lengthIntvl = length / lengthNum;
            float depthIntvl = depth / depthNum;

            //All the points of the terrain based on width/depth and scaled to requirements.
            Vector3[] vertices = new Vector3[(lengthNum + 1) * (depthNum + 1)];
            Color[] colors = new Color[vertices.Length];
            Vector2[] uvs = new Vector2[vertices.Length];

            //Set Verts/colors/uvs based on Perlin noise
            for (int d = 0, item = 0; d <= depthNum; d++)
            {
                float z = ((float)d * lengthIntvl) / (perlinNoiseScale * 50);
                for (int l = 0; l <= lengthNum; l++, item++)
                {
                    float x = ((float)l * lengthIntvl) / (perlinNoiseScale * 50);
                    float y = Mathf.PerlinNoise(x, z);
                    Vector2 randDisplace = Vector2.zero;
                    if (randomVertexDisplacement) randDisplace = new Vector2(Random.Range(-vertDisplace.x, vertDisplace.x), Random.Range(-vertDisplace.y, vertDisplace.y));
                    vertices[item] = new Vector3((l * lengthIntvl) + randDisplace.x, y * heightMult * 5, (d * depthIntvl) + randDisplace.y);
                    colors[item] = colorHeight.Evaluate(y);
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
            SetupTerrainShader(new Vector2(0, heightMult * 5));
            return mesh;
        }

        void SetupTerrainShader(Vector2 mapFrom)
        {
            mat.SetVector("_HeightMap", mapFrom);
        }
    }

    [CustomEditor(typeof(TerrainMeshGeneration))]
    public class TerrainMeshGeneratorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            TerrainMeshGeneration terrain = (TerrainMeshGeneration)target;
            DrawDefaultInspector();

            if (GUILayout.Button("Generate terrain"))
            {
                terrain.Start();
            }
        }
    }
}