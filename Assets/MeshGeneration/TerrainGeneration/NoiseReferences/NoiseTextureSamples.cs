using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// This allows the user to create multiple noises and layer them in a way that suits them.
/// </summary>
[System.Serializable]
public struct NoiseTextureSamples
{
    [SerializeField] string tag;
    [SerializeField] Vector2 mapHeight;
    [SerializeField] List<NoiseTextureOperation> noiseTextures;
    internal float SampleNoiseList(float x, float y) { 
        if (noiseTextures.Count < 1) return 0;
        float val = noiseTextures[0].SampleTextures(x,y);
        
        for (int i = 1; i < noiseTextures.Count; i++)
        {
            switch (noiseTextures[i].operation)
            {
                case Operators.Add: val+=noiseTextures[i].SampleTextures(x,y); break;
                case Operators.Subtract: val-=noiseTextures[i].SampleTextures(x,y); break;
                case Operators.Multiply: val*=noiseTextures[i].SampleTextures(x,y); break;
            }
        }

        return val * mapHeight.y;
    }
}

//Allows multiple options for handling noise layers with operations
[System.Serializable]
public struct NoiseTextureOperation
{
    [SerializeField] public Operators operation;
    [SerializeField] List<NoiseTexture> noiseTextures;
    internal float SampleTextures(float x, float y) => noiseTextures.Sum(n => n.GetNoiseValue(x,y));
}

public enum Operators
{
    Add,
    Subtract,
    Multiply,
}