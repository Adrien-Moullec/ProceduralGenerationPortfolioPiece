using UnityEngine;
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
    static Vector3 Gradient(int x, int y, int z, int seed)
    {
        int hash = x * 374761393
                 + y * 668265263
                 + z * 2147483647
                 ^ seed * 1274126177;

        hash = (hash ^ (hash >> 13)) * 1274126177;
        hash ^= hash >> 16;

        float theta = (hash & 0xFFFF) / 65535f * Mathf.PI * 2f;
        float zVal = ((hash >> 16) & 0xFFFF) / 65535f * 2f - 1f;
        float r = Mathf.Sqrt(1f - zVal * zVal);

        return new Vector3(
            r * Mathf.Cos(theta),
            r * Mathf.Sin(theta),
            zVal
        );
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

        Vector2 g00 = Gradient(x0, y0, seed);
        Vector2 g10 = Gradient(x1, y0, seed);
        Vector2 g01 = Gradient(x0, y1, seed);
        Vector2 g11 = Gradient(x1, y1, seed);

        float d00 = Vector2.Dot(g00, new Vector2(dx, dy));
        float d10 = Vector2.Dot(g10, new Vector2(dx - 1, dy));
        float d01 = Vector2.Dot(g01, new Vector2(dx, dy - 1));
        float d11 = Vector2.Dot(g11, new Vector2(dx - 1, dy - 1));

        float u = Fade(dx);
        float v = Fade(dy);

        float nx0 = Mathf.Lerp(d00, d10, u);
        float nx1 = Mathf.Lerp(d01, d11, u);

        return Mathf.Lerp(nx0, nx1, v);
    }
    public static float Perlin3D(Vector3 pos, int seed = 0)
    {
        return Perlin3D(pos.x, pos.y, pos.z, seed);
    }
    public static float Perlin3D(float x, float y, float z, int seed = 0)
    {
        int x0 = Mathf.FloorToInt(x);
        int x1 = x0 + 1;
        int y0 = Mathf.FloorToInt(y);
        int y1 = y0 + 1;
        int z0 = Mathf.FloorToInt(z);
        int z1 = z0 + 1;

        float dx = x - x0;
        float dy = y - y0;
        float dz = z - z0;

        Vector3 g000 = Gradient(x0, y0, z0, seed);
        Vector3 g100 = Gradient(x1, y0, z0, seed);
        Vector3 g010 = Gradient(x0, y1, z0, seed);
        Vector3 g110 = Gradient(x1, y1, z0, seed);
        Vector3 g001 = Gradient(x0, y0, z1, seed);
        Vector3 g101 = Gradient(x1, y0, z1, seed);
        Vector3 g011 = Gradient(x0, y1, z1, seed);
        Vector3 g111 = Gradient(x1, y1, z1, seed);

        float d000 = Vector3.Dot(g000, new Vector3(dx, dy, dz));
        float d100 = Vector3.Dot(g100, new Vector3(dx - 1, dy, dz));
        float d010 = Vector3.Dot(g010, new Vector3(dx, dy - 1, dz));
        float d110 = Vector3.Dot(g110, new Vector3(dx - 1, dy - 1, dz));
        float d001 = Vector3.Dot(g001, new Vector3(dx, dy, dz - 1));
        float d101 = Vector3.Dot(g101, new Vector3(dx - 1, dy, dz - 1));
        float d011 = Vector3.Dot(g011, new Vector3(dx, dy - 1, dz - 1));
        float d111 = Vector3.Dot(g111, new Vector3(dx - 1, dy - 1, dz - 1));

        float u = Fade(dx);
        float v = Fade(dy);
        float w = Fade(dz);

        float x00 = Mathf.Lerp(d000, d100, u);
        float x10 = Mathf.Lerp(d010, d110, u);
        float x01 = Mathf.Lerp(d001, d101, u);
        float x11 = Mathf.Lerp(d011, d111, u);

        float r1 = Mathf.Lerp(x00, x10, v);
        float r2 = Mathf.Lerp(x01, x11, v);

        return Mathf.Lerp(y0, y1, w);
    }
}
