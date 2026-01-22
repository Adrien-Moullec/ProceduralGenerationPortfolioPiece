using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RenderTerrainPoints
{
    public int pointStep;
    public bool loadOnPoint = true;
    public RenderPointsStrategy loadPointStyle;
    public List<Vector3> points;
}

[Serializable]
public enum RenderPointsStrategy
{
    RenderInSquare,
    RenderInDirection
}