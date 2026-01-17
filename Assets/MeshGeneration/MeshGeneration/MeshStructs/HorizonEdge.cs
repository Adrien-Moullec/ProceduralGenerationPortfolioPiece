using UnityEngine;

namespace MeshGeneration
{
    [System.Serializable]
    public struct HorizonEdge
    {
        public int edgeHolder;
        public Vector3 point1, point2;
        public HorizonEdge(int edgeHolder, Vector3 p1, Vector3 p2)
        {
            this.edgeHolder = edgeHolder;
            point1 = p1;
            point2 = p2;
        }
    }
}