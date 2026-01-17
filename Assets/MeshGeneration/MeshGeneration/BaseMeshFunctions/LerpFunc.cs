using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

namespace MeshGeneration
{
    public static partial class BaseGenerationFunctions
    {
        public static class LerpFunc {
            static float Rebound01(float a)
            {
                float x = a % 2;
                return x < 1 ? x : 2 - x;
            }
            public static float StraightLerp(float min, float max, float alpha) => Mathf.Lerp(min, max, Rebound01(alpha));
            public static float CogLerp(float min, float max, float alpha) => Mathf.Lerp(min, max, Rebound01(Mathf.RoundToInt(alpha)));
        }
    }
}