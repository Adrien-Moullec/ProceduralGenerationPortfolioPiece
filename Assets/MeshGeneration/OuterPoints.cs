using System.Collections.Generic;
using UnityEngine;

public static class OuterPoints
{
    public static List<Vector3> GetStepPoints(Vector3 centre, int length, int step=1)
    {
        step = Mathf.Clamp(step,-4,4);
        
        Vector3 currentPoint = centre + new Vector3(step * length, 0, step * length);
        List<Vector3> output = new();
        output.Add(currentPoint);
        for (int i = 0; i<step*2; i++)
            output.Add(currentPoint-=Vector3.right*length);
        for (int i = 0; i<step*2; i++)
            output.Add(currentPoint-=Vector3.forward*length);
        for (int i = 0; i<step*2; i++)
            output.Add(currentPoint+=Vector3.right*length);
        for (int i = 0; i<step*2-1; i++)
            output.Add(currentPoint+=Vector3.forward*length);
        return output;
    }
}
