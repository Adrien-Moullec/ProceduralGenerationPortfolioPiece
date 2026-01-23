using UnityEngine;

/// <summary>
/// This is a custom Perlin noise script that was made (with the help of Overstack Query website - see README) to be better than the Unity Perlin noise since Unity noise reflects itself in x and y axis.
/// </summary>
public static class NoiseGeneration
{
    static float Fade(float t)
    {
        return t * t * t * (t * (t * 6 - 15) + 10);
    }

    static Vector2 Gradient(int x, int y, int seed)
    {
        int hash = x * 374761393 + y * 668265263 ^ seed * 1442695041;
        hash = (hash ^ (hash >> 13)) * 1274126177;
        hash ^= hash >> 16;

        float angle = (hash & 0xFFFF) / 65535f * Mathf.PI * 2f;
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }
    public static float Perlin2D(Vector2 vec, int seed = 0)
    {
        return Perlin2D(vec.x, vec.y, seed);
    }
    public static float Perlin2D(float x, float y, int seed = 0)
    {
        int x0 = Mathf.FloorToInt(x);
        int y0 = Mathf.FloorToInt(y);
        int x1 = x0 + 1;
        int y1 = y0 + 1;

        float dx = x - x0;
        float dy = y - y0;

        float d00 = Vector2.Dot(Gradient(x0, y0, seed), new Vector2(dx, dy));
        float d10 = Vector2.Dot(Gradient(x1, y0, seed), new Vector2(dx - 1, dy));
        float d01 = Vector2.Dot(Gradient(x0, y1, seed), new Vector2(dx, dy - 1));
        float d11 = Vector2.Dot(Gradient(x1, y1, seed), new Vector2(dx - 1, dy - 1));

        float u = Fade(dx);
        float v = Fade(dy);

        float nx0 = Mathf.Lerp(d00, d10, u);
        float nx1 = Mathf.Lerp(d01, d11, u);

        return Mathf.Lerp(nx0, nx1, v) * 1.4142f;
    }
}
