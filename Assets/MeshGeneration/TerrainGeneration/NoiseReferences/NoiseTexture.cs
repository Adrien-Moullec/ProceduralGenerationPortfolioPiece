using UnityEngine;

[System.Serializable]
public struct NoiseTexture
{
    [SerializeField] NoiseTextureEnum noiseType;
    [SerializeField] Vector2 noiseScale;
    [SerializeField, Range(0,1)] float boundaryMin;
    [SerializeField, Range(0,1)] float boundaryMax;
    [SerializeField, Range(-1,1)] float addBase;
    public float GetNoiseValue(float x, float y)
    {
        switch (noiseType)
        {
            case NoiseTextureEnum.PerlinNoise: return Mathf.Clamp01(Mathf.Lerp(boundaryMin, boundaryMax, Mathf.PerlinNoise(x * noiseScale.x,y * noiseScale.y)) + addBase);
            case NoiseTextureEnum.CustomPerlinNoise: return Mathf.Clamp01(Mathf.Lerp(boundaryMin, boundaryMax, GetPerlinHeight(x,y,noiseScale.x,noiseScale.y)) + addBase);
            case NoiseTextureEnum.RandomNoise: return Mathf.Clamp01(Mathf.Lerp(boundaryMin, boundaryMax, Random.Range(0f,1f)) + addBase);
            default: return Mathf.Clamp01(addBase);
        }
    }
    public static float GetPerlinHeight(float x, float y, float noiseScaleX, float noiseScaleY) => NoiseGeneration.Perlin2D(x * noiseScaleX, y * noiseScaleY);
}
