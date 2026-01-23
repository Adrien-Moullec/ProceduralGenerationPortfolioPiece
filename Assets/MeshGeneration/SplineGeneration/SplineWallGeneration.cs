using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/// <summary>
/// Procedurally generates stacked wall segments along a spline
/// with per-variant spawn rules, priorities, layers, scaling, and pooling
/// </summary>
public class SplineWallGeneration : SplineProceduralGeneration
{
    [Header("Wall Dimensions")]
    [SerializeField] private float wallHeight = 3f;
    [SerializeField] private float wallThickness = 0.25f;

    [Header("Wall Layers")]
    [SerializeField, Min(1)] private int wallLayers = 1;
    [SerializeField] private float layerHeightOffset = 3f;

    [Header("Wall Variants")]
    [SerializeField] private List<WallVariant> wallVariants = new();

    [Header("Global Noise")]
    [SerializeField] private float noiseScale = 0.25f;
    [SerializeField] private int noiseSeed = 1337;

    private float totalWeight;

    public void Pool()
    {
        InitializePools();
    }

    //Create pools of objects to avoid Unity Crashing
    private void InitializePools()
    {
        foreach (var variant in wallVariants)
        {
            variant.pool.Clear();

            if (variant.prefab == null)
                continue;

            for (int i = 0; i < variant.poolSize; i++)
            {
                GameObject obj = Instantiate(variant.prefab, transform);
                obj.SetActive(false);
                variant.pool.Add(obj);
            }
        }
    }

    #region Variant Options
    //Retrieve wall tile of certain type
    private GameObject GetFromVariantPool(WallVariant variant)
    {
        foreach (var obj in variant.pool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        GameObject newObj = Instantiate(variant.prefab, transform);
        variant.pool.Add(newObj);
        return newObj;
    }

    //Rules for being allowed to spawn a tile on a "square" along the spline
    private bool CanVariantSpawn(WallVariant variant, int segmentIndex, int layer)
    {
        if (!variant.allowedLayers.Contains(layer) && variant.allowedLayers.Count > 0)
            return false;

        switch (variant.spawnMethod)
        {
            case WallSpawnMethod.Random:
                if (totalWeight <= 0f) return false;
                return Random.value <= variant.weight / totalWeight;

            case WallSpawnMethod.Perlin:
                float perlin = Mathf.PerlinNoise(
                    (segmentIndex + variant.noiseSeedOffset) * variant.noiseScale,
                    (layer + noiseSeed) * variant.noiseScale
                );
                return perlin >= variant.noiseThreshold;

            case WallSpawnMethod.Staggered:
                return (segmentIndex + layer) % 2 == 0;

            case WallSpawnMethod.Fill:
                return true;
        }

        return false;
    }

    //Find the strongest wall variant that can spawn at [segmentIndex, layer]
    private WallVariant GetVariantForTile(int segmentIndex, int layer)
    {
        WallVariant chosen = null;
        int bestPriority = int.MinValue;

        foreach (var variant in wallVariants)
        {
            if (variant.prefab == null)
                continue;

            if (!CanVariantSpawn(variant, segmentIndex, layer))
                continue;

            if (variant.priority > bestPriority)
            {
                bestPriority = variant.priority;
                chosen = variant;
            }
        }

        return chosen;
    }
    #endregion

    //Disable all pooled objects and start respawning them along the spline
    public override void GenerateTrack()
    {
        foreach (var variant in wallVariants)
            foreach (var obj in variant.pool)
                obj.SetActive(false);

        if (splinePoints.Count < 2)
            return;

        //Get the best suited wall for each tile and position them so they stand between each 2 points along the spline
        for (int i = 0; i < splinePoints.Count - 1; i++)
        {
            SplinePoint current = splinePoints[i];
            SplinePoint next = splinePoints[i + 1];

            Vector3 direction = (next.point - current.point).normalized;
            Quaternion rotation = Quaternion.LookRotation(direction, current.normal);

            float length = Vector3.Distance(current.point, next.point);
            Vector3 basePosition = Vector3.Lerp(current.point, next.point, 0.5f);

            //Handle wall layers
            for (int layer = 0; layer < wallLayers; layer++)
            {
                WallVariant variant = GetVariantForTile(i, layer);
                if (variant == null)
                    continue;
                GameObject wall = GetFromVariantPool(variant);
                wall.transform.SetPositionAndRotation(
                    basePosition + Vector3.up * (layer * layerHeightOffset),
                    rotation
                );
                Vector3 baseScale = new Vector3(
                    wallThickness,
                    wallHeight,
                    length
                );
                wall.transform.localScale = Vector3.Scale(
                    baseScale,
                    variant.scaleMultiplier
                );
            }
        }
    }
}

public enum WallSpawnMethod
{
    Fill,
    Random,
    Perlin,
    Staggered
}

[System.Serializable]
public class WallVariant
{
    public GameObject prefab;
    public WallSpawnMethod spawnMethod = WallSpawnMethod.Random;
    public int priority = 0;
    public List<int> allowedLayers = new() { 0 };
    [Range(0f,100)] public float weight = 1f;
    [Range(0f, 1f)] public float noiseThreshold = 0.5f;
    public float noiseScale = 0.25f;
    public int noiseSeedOffset = 0;
    public Vector3 scaleMultiplier = Vector3.one;
    public int poolSize = 50;
    [HideInInspector] public List<GameObject> pool = new();
}

[CustomEditor(typeof(SplineWallGeneration))]
public class SplineWallGenerationEditor : Editor
{
    public override void OnInspectorGUI()
    {
        SplineWallGeneration generator = (SplineWallGeneration)target;

        if (GUILayout.Button("Generate Points"))
            generator.Generate();

        if (GUILayout.Button("Generate Pool"))
            generator.Pool();

        if (GUILayout.Button("Generate Walls"))
            generator.GenerateTrack();

        DrawDefaultInspector();
    }
}
