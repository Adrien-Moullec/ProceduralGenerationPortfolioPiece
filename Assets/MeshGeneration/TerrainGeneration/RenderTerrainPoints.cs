using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// These are structs to help with loading and unloading chunks. pointStep is the distance away from the player in coordinates, loadOnPoint sets whether a chunk loads or unloads, RenderPointStyle is how the points are calculated.
/// </summary>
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