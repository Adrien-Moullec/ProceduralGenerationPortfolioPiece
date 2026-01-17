using System.Collections.Generic;
using UnityEngine;


namespace MeshGeneration
{
    public static partial class BaseGenerationFunctions
    {
        public static class TriFunc
        {
            public static bool HasCommonSide(Tri face1, Tri face2, out HorizonEdge horizonEdge)
            {
                List<Vector3> f1 = face1.points;
                List<Vector3> f2 = face2.points;
                for (int i = 0; i < 3; i++)
                    for (int j = 2; j > -1; j--)
                    {
                        if ((f1[i] == f2[j] && f1[(i + 1) % 3] == f2[(j + 1) % 3]) || (f1[(i + 1) % 3] == f2[j] && f1[i] == f2[(j + 1) % 3]))
                        {
                            horizonEdge = new HorizonEdge(-1, f1[(i + 1) % 3], f1[i]);
                            return true;
                        }
                    }

                horizonEdge = default;
                return false;
            }
        }
    }
}