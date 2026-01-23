using System.Collections.Generic;
using UnityEngine;

namespace MeshGeneration
{
    public static partial class BaseGenerationFunctions
    {
        /// <summary>
        /// These functions are for generating fields of Vector3 points
        /// </summary>
        public static class PointsFunc
        {
            public static List<Vector3> GenerateInSphereArea(int genNum, Vector3 centre, float size)
            {
                List<Vector3> points = new List<Vector3>();
                Vector3 point;
                for (int i = 0; i < genNum; i++)
                {
                    do
                    {
                        point = new Vector3(Random.Range(-size, size), Random.Range(-size, size), Random.Range(-size, size));
                    }
                    while (Vector3.Distance(point, Vector3.zero) < size);
                    points.Add(point + centre);
                }
                return points;
            }
            public static List<Vector3> GenerateInCubeArea(int genNum, Vector3 centre, float size)
            {
                List<Vector3> points = new List<Vector3>();
                for (int i = 0; i < genNum; i++)
                {
                    points.Add(centre + new Vector3(Random.Range(-size, size), Random.Range(-size, size), Random.Range(-size, size)));
                }
                return points;
            }
            public static List<Vector3> GetPolygonPoints(int genNum, Vector3 centre, float radiusMin, float radiusMax, int variationNum)
            {
                List<Vector3> points = new List<Vector3>();
                float angle;
                float x;
                float z;
                float variationAlpha;
                for (int i = 0; i < genNum; i++)
                {
                    angle = i * Mathf.PI * 2 / genNum;
                    variationAlpha = 2.0f * variationNum * i / genNum;

                    x = Mathf.Cos(angle);
                    z = Mathf.Sin(angle);

                    points.Add(new Vector3(x, 0, z) * (radiusMin + LerpFunc.StraightLerp(radiusMin, radiusMax, variationAlpha)) + centre);
                }
                return points;
            }
        }
    }
}