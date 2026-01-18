using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using Unity.Collections;
using System.Linq;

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
        [SerializeField] TerrainChunk baseChunkObject;
        [SerializeField, Range(0, 100)] int chunkLength = 20;
        [SerializeField, Range(0.1f, 10f)] float vertexDensity = 1;
        [SerializeField, Range(0, 100f)] float heightMultiplier = 2f;
        private float height { get => heightMultiplier; }

        [Space]
        [Header("Noise Options")]
        [SerializeField] NoiseTextureSamples noiseSamples;

        [Space]
        [Header("Textures and Colours")]

        //Private
        [SerializeField] List<TerrainChunk> chunks;
        #endregion

        public void Start()
        {
            chunks.Remove(null);
            for (int i = -1; i < 2; i++)
            {
                for (int j = -1; j < 2; j++)
                {
                    GenerateTerrain(new Vector2Int(i, j));
                }
            }
        }


        TerrainChunk GenerateTerrain(Vector2Int coordinate)
        {
            TerrainChunk terrainChunk;
            if (!chunks.Any(x => x.Coordinates == coordinate))
            {
                Debug.Log("Already have "+coordinate);
                terrainChunk = Instantiate(baseChunkObject);
                chunks.Add(terrainChunk);
            }
            else
            {
                terrainChunk = chunks.First(x => x.Coordinates == coordinate);
            }
            terrainChunk.Coordinates = coordinate;

            MeshFilter meshFilter = terrainChunk.meshFilter;
            meshFilter.gameObject.SetActive(true);
            meshFilter.transform.parent = this.transform;
            Vector3 pos = IntIDToWorldCoordinates(coordinate, chunkLength);
            meshFilter.mesh = CreateChunkMesh(chunkLength, vertexDensity, height, pos, noiseSamples);
            meshFilter.transform.position = pos;

            return terrainChunk;
        }

        public static Mesh CreateChunkMesh(int length, float density, float height, Vector3 pos, NoiseTextureSamples noise)
        {
            float boundary = length / 2f;
            int lengthNum = Mathf.Max(2, Mathf.FloorToInt(length / density));
            float interval = 1f / lengthNum;
            //Mathf.Lerp(-boundary,boundary,interval * x);

            //All the points of the terrain based on width/depth and scaled to requirements.
            Vector3[] vertices = new Vector3[(lengthNum + 1) * (lengthNum + 1)];
            Color[] colors = new Color[vertices.Length];
            Vector2[] uvs = new Vector2[vertices.Length];

            //Set Verts/colors/uvs based on Perlin noise
            for (int d = 0, vertId = 0; d <= lengthNum; d++)
            {
                float z = Mathf.Lerp(-boundary, boundary, d * interval);
                for (int l = 0; l <= lengthNum; l++, vertId++)
                {
                    float x = Mathf.Lerp(-boundary, boundary, interval * l);
                    Debug.Log("Boundary = "+boundary+", LengthNum & interval = "+lengthNum+","+interval);
                    float y = noise.SampleNoiseList(x + pos.x, z + pos.z);
                    vertices[vertId] = new Vector3(x, y * height, z);
                    colors[vertId] = Color.white;
                    uvs[vertId] = new Vector2((float)x / lengthNum, (float)z / lengthNum);
                }
            }

            //z/x are dimensions, v = next vertice, t = tri number
            int[] triangles = new int[lengthNum * lengthNum * 6];
            for (int z = 0, tri = 0, vert = 0; z < lengthNum; z++, vert++)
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

        public static Vector3 IntIDToWorldCoordinates(Vector2Int coordinates, int Length) =>
            new Vector3(
                coordinates.x * Length,
                0,
                coordinates.y * Length
            );

        public static Mesh CreateChunkMeshOld(int length, float density, float height, NoiseTextureSamples noise)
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
            for (int d = 0, vertId = 0; d <= depthNum; d++)
            {
                float z = d * lengthIntvl;
                for (int l = 0; l <= lengthNum; l++, vertId++)
                {
                    float x = l * lengthIntvl;
                    float y = noise.SampleNoiseList(x, z);
                    vertices[vertId] = new Vector3(l * lengthIntvl, y * height, d * depthIntvl);
                    colors[vertId] = Color.white;
                    uvs[vertId] = new Vector2((float)x / lengthNum, (float)z / depthNum);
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