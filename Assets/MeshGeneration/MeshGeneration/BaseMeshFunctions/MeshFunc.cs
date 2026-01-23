using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MeshGeneration
{
    public static partial class BaseGenerationFunctions
    {
        public static class MeshFunc
        {
            /// <summary>
            /// This function processes a list of custom tris and returns a mesh.
            /// </summary>
            /// <param name="tris"></param>
            /// <param name="meshName"></param>
            /// <returns></returns>
            public static Mesh TrisToMesh(List<Tri> tris, string meshName = "")
            {
                Mesh mesh = new Mesh();
                List<Vector3> vertices = new List<Vector3>();
                List<int> triangles = new List<int>();

                int vertId;
                foreach (Tri tri in tris)
                {
                    foreach (Vector3 point in tri.points)
                    {
                        vertId = vertices.IndexOf(point);
                        if (vertId == -1)
                        {
                            vertices.Add(point);
                            triangles.Add(vertices.Count - 1);
                        }
                        else triangles.Add(vertId);
                    }
                }

                //Box Mapping / Triplanar UV mapping Technique - ChatGPT query
                List<Vector2> uvs = new List<Vector2>();
                foreach (Vector3 v in vertices)
                {
                    Vector3 absV = new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
                    if (absV.y > absV.x && absV.y > absV.z)
                        uvs.Add(new Vector2(v.x, v.z));
                    else if (absV.x > absV.z)
                        uvs.Add(new Vector2(v.y, v.z));
                    else
                        uvs.Add(new Vector2(v.x, v.y));
                }
                
                //Finalize mesh
                mesh.Clear();
                mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.vertices = vertices.ToArray();
                mesh.triangles = triangles.ToArray();
                mesh.uv = uvs.ToArray();
                mesh.RecalculateNormals();
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                mesh.Optimize();
                mesh.name = meshName;
                return mesh;
            }

            //Code for making 2D mesh faces.
            public static Mesh GeneratePolygonMeshFromCentrePoint(List<Vector3> points, Vector3 centre, bool doubleSided = false)
            {
                List<Tri> faces = new List<Tri>();
                for (int i = 0; i < points.Count; i++)
                {
                    faces.Add(new Tri(centre, points[(i + 1) % points.Count], points[i]));
                    if (doubleSided) faces.Add(new Tri(centre, points[i], points[(i + 1) % points.Count]));
                }
                return TrisToMesh(faces, meshName: "PolygonMesh");
            }
        }
    }
}