using UnityEngine;
public static class NoiseGeneration
{
    public static float Fade01(float n) => n * (n * (n * 6 - 15) + 10);

    public static float Perlin2D(Vector2 vec, int seed = 0)
    {
        return Perlin2D(vec.x,vec.y,seed);
    }
    public static float Perlin2D(float x, float y, int seed = 0)
    {
        int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
        int x1 = x0+1, y1 = y0 + 1;

        float dx = x-x0, dy = y-y0;

        Vector2 x0y0 = RandomVector2(new System.Random((new Vector2(x0,y0)).GetHashCode()));
        Vector2 x1y0 = RandomVector2(new System.Random((new Vector2(x1,y0)).GetHashCode()));
        Vector2 x0y1 = RandomVector2(new System.Random((new Vector2(x0,y1)).GetHashCode()));
        Vector2 x1y1 = RandomVector2(new System.Random((new Vector2(x1,y1)).GetHashCode()));

        float x0y0Tox1y0Dot = Vector2.Dot(x0y0,x1y0),
            x0y0Tox0y1Dot = Vector2.Dot(x0y0,x0y1),
            x1y1Tox1y0Dot = Vector2.Dot(x1y1,x1y0),
            x1y1Tox0y1Dot = Vector2.Dot(x1y1,x0y1);

        float u = Fade01(dx), v = Fade01(dy);
        return Mathf.Lerp(
            Mathf.Lerp(x0y0Tox1y0Dot, x0y0Tox0y1Dot, u), 
            Mathf.Lerp(x1y1Tox1y0Dot, x1y1Tox0y1Dot, v), 
            v);
    }
    public static float Perlin3D(float x, float y, int seed = 0)
    {
        int x0 = Mathf.FloorToInt(x);
        int x1 = Mathf.CeilToInt(x);
        int y0 = Mathf.FloorToInt(y);
        int y1 = Mathf.CeilToInt(y);
        int z0 = Mathf.FloorToInt(y);
        int z1 = Mathf.CeilToInt(y);
        return 0;
    }
    
    public static Vector2 RandomVector2(System.Random rng)
    {
        return new Vector2(
            (float)(rng.NextDouble() * 2 - 1),
            (float)(rng.NextDouble() * 2 - 1)
        ).normalized;
    }

    public static Vector3 RandomVector3(int seed)
    {
        System.Random rng = new System.Random(seed);
        return new Vector3(
            (float)(rng.NextDouble() * 2 - 1),
            (float)(rng.NextDouble() * 2 - 1), 
            (float)(rng.NextDouble() * 2 - 1)).normalized;
    }
}
