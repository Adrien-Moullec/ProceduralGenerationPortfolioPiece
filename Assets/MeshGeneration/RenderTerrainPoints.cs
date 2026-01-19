using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RenderTerrainPoints
{
    public int pointStep;
    public List<Vector3> points;
    public Color pointColor;
    public LodSetting LOD;
}

[Serializable]
public struct LodSetting
{
    public float LodDistance;
    public float Density;
}