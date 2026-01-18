using UnityEngine;

[System.Serializable]
public struct NoiseTexture
{
    [SerializeField] NoiseTextureEnum noiseType;
    [SerializeField] Vector2 noiseScale;
    [SerializeField] Vector2 boundary;
    [SerializeField, Range(-1,1)] float addBase;
    public float GetNoiseValue(float x, float y)
    {
        switch (noiseType)
        {
            case NoiseTextureEnum.PerlinNoise: return Mathf.Clamp01(Mathf.Lerp(Mathf.Clamp01(boundary.x), Mathf.Clamp01(boundary.y), GetPerlinHeight(x,y,noiseScale.x,noiseScale.y)) + addBase);
            case NoiseTextureEnum.RandomNoise: return Mathf.Clamp01(Mathf.Lerp(Mathf.Clamp01(boundary.x), Mathf.Clamp01(boundary.y), Random.Range(0f,1f)) + addBase);
            default: return Mathf.Clamp01(addBase);
        }
    }
    public static float GetPerlinHeight(float x, float y, float noiseScaleX, float noiseScaleY) => NoiseGeneration.Perlin2D(x * noiseScaleX, y * noiseScaleY);
}
