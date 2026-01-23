using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// These 'step points' are for getting points outwards of a position to help with terrain chunk loading
/// </summary>
public static class OuterPoints
{
    public static List<Vector3> GetStepPoints(RenderPointsStrategy renderPointsStrategy, Vector3 centre, int length, int step = 1)
    {
        switch (renderPointsStrategy)
        {
            case RenderPointsStrategy.RenderInSquare: return SquarePoints(centre, length, step);
            case RenderPointsStrategy.RenderInDirection: return DirectionPoints(centre,length,step);
            default: return new List<Vector3>();
        }
    }
    static List<Vector3> DirectionPoints(Vector3 centre, int length, int step = 1)
    {
        return new List<Vector3>()
        {
            centre + (Vector3.left * length * step),
            centre + (Vector3.right * length * step),
            centre + (Vector3.forward * length * step),
            centre + (Vector3.back * length * step)
        };
    }
    static List<Vector3> SquarePoints(Vector3 centre, int length, int step = 1)
    {
        step = Mathf.Clamp(step, -4, 4);

        Vector3 currentPoint = centre + new Vector3(step * length, 0, step * length);
        List<Vector3> output = new();
        output.Add(currentPoint);
        for (int i = 0; i < step * 2; i++)
            output.Add(currentPoint -= Vector3.right * length);
        for (int i = 0; i < step * 2; i++)
            output.Add(currentPoint -= Vector3.forward * length);
        for (int i = 0; i < step * 2; i++)
            output.Add(currentPoint += Vector3.right * length);
        for (int i = 0; i < step * 2 - 1; i++)
            output.Add(currentPoint += Vector3.forward * length);
        return output;
    }
}
