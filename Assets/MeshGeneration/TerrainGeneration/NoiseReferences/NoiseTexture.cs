using UnityEngine;

/// <summary>
/// Simple noise choice system for the user to tailor their randomness
/// </summary>
[System.Serializable]
public struct NoiseTexture
{
    [SerializeField] NoiseTextureEnum noiseType;
    [SerializeField] Vector2 noiseScale;
    [SerializeField, Range(0,100)] float boundaryMin;
    [SerializeField, Range(0,100)] float boundaryMax;
    public float GetNoiseValue(float x, float y)
    {
        switch (noiseType)
        {
            case NoiseTextureEnum.PerlinNoise: return Mathf.Lerp(boundaryMin, boundaryMax, Mathf.PerlinNoise(x * noiseScale.x,y * noiseScale.y));
            case NoiseTextureEnum.CustomPerlinNoise: return /*Mathf.Clamp01(Mathf.Lerp(boundaryMin, boundaryMax,*/ GetPerlinHeight(x,y,noiseScale.x,noiseScale.y);
            case NoiseTextureEnum.RandomNoise: return Mathf.Lerp(boundaryMin, boundaryMax, Random.Range(0f,1f));
            default: return 0;
        }
    }
    public static float GetPerlinHeight(float x, float y, float noiseScaleX, float noiseScaleY) => NoiseGeneration.Perlin2D(x * noiseScaleX, y * noiseScaleY);
}
