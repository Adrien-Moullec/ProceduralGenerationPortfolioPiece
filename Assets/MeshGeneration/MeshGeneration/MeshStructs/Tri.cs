using System.Collections.Generic;
using UnityEngine;

namespace MeshGeneration
{
    [System.Serializable]
    /// <summary>
    /// Struct of 3 points that make a triangle of a mesh.
    /// Points must be sorted separately.
    /// a,b,c is the order to make the triangle face outwards.
    /// <summary>
    public struct Tri
    {
        public Vector3 a, b, c;
        public Vector3 normal;
        public Vector3 average;
        public List<Vector3> points
        {
            get
            {
                return new List<Vector3>() {
                a,b,c
            };
            }
        }
        public Tri(Vector3 a, Vector3 b, Vector3 c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            normal = Vector3.Cross(b - a, c - a).normalized;
            average = (a + b + c) / 3;
        }
    }
}