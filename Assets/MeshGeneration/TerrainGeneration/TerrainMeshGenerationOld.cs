using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine.UIElements;

namespace MeshGeneration
{
    public class TerrainMeshGenerationOld : MonoBehaviour
    {        
        public static Mesh CreateChunkMesh(int length, float density, float height, Vector3 pos, NoiseTextureSamples noise)
        {
            float boundary = length / 2f;
            int lengthNum = Mathf.Max(2, Mathf.FloorToInt(length / density));
            float interval = 1f / lengthNum;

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
    }
}