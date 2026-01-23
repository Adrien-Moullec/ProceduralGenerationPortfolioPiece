using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System;

public class TrainTrackGeneration : SplineProceduralGeneration
{
    [Header("Measurements")]
    [SerializeField] private float outer = 1f;
    [SerializeField] private Vector3 scale = Vector3.one;
    [SerializeField] private Vector3 beamScale = Vector3.one;

    [Header("Prefabs")]
    [SerializeField] private GameObject wood;
    [SerializeField] private GameObject crossBeamPrefab;

    [Space]
    [Header("Wood noise")]
    [SerializeField] private float woodAskew = 3f;
    [SerializeField] private float crossBeamAskew = 2f;
    [SerializeField] private float noiseScale = 0.25f;
    [SerializeField] private int noiseSeed = 1337;

    [Header("Pooling")]
    [SerializeField] private int poolSize = 100;

    private List<GameObject> pool = new();
    private List<GameObject> crossBeamPool = new();
    private List<Rail> rails = new();


    public void Awake()
    {
        InitializePool();
    }

    //Pool all the wood beams
    private void InitializePool()
    {
        pool.Clear();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(wood, transform);
            obj.SetActive(false);
            pool.Add(obj);
        }

        crossBeamPool.Clear();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(crossBeamPrefab, transform);
            obj.SetActive(false);
            crossBeamPool.Add(obj);
        }
    }

    //retrieve an unactive rail object
    private GameObject GetFromPool()
    {
        foreach (var obj in pool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }
        GameObject objNew = Instantiate(wood, transform);
        pool.Add(objNew);
        return objNew;
    }

    //Get a cross beam from the pool
    private GameObject GetCrossBeamFromPool()
    {
        foreach (var obj in crossBeamPool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        GameObject objNew = Instantiate(crossBeamPrefab, transform);
        crossBeamPool.Add(objNew);
        return objNew;
    }

    //Spawn the wood beams in a specific position and tailored scaling to make a fitting rail spline.
    public override void GenerateTrack()
    {
        foreach (var obj in pool)
            obj.SetActive(false);
        foreach (var obj in crossBeamPool)
            obj.SetActive(false);

        rails.Clear();

        for (int i = 0; i < splinePoints.Count - 1; i++)
        {
            var current = splinePoints[i];
            var next = splinePoints[i + 1];

            GameObject g1 = GetFromPool();
            GameObject g2 = GetFromPool();
            GameObject cross = GetCrossBeamFromPool();

            Vector3 tangent = (next.point - current.point).normalized;
            Quaternion woodRot = Quaternion.LookRotation(tangent, current.normal);
            float woodNoise = Mathf.PerlinNoise(i * noiseScale, noiseSeed) * 2f - 1f;
            float woodAngle = woodNoise * woodAskew;
            woodRot *= Quaternion.AngleAxis(woodAngle, Vector3.forward);
            g1.transform.rotation = woodRot;
            g2.transform.rotation = woodRot;
            Quaternion crossRot = Quaternion.LookRotation(current.left, current.normal);

            cross.transform.rotation = crossRot;

            Rail r = new Rail(current, g1, g2, cross);
            r.SetDisplacement(outer, next);
            r.SetScale(next, scale, beamScale, outer);

            rails.Add(r);
        }
    }

    void OnValidate()
    {
        if (rails != null && splinePoints.Count > 1)
        {
            for (int i = 0; i < rails.Count; i++)
            {
                if (i < splinePoints.Count - 1)
                {
                    rails[i].SetDisplacement(outer, splinePoints[i + 1]);
                    rails[i].SetScale(splinePoints[i + 1], scale, beamScale, outer);
                }
            }
        }
    }
}

[CustomEditor(typeof(TrainTrackGeneration))]
public class TrainTrackGenerationEditor : Editor
{
    public override void OnInspectorGUI()
    {
        TrainTrackGeneration generator = (TrainTrackGeneration)target;

        if (GUILayout.Button("Generate Points"))
        {
            generator.Generate();
        }

        if (GUILayout.Button("Generate Pool"))
        {
            generator.Awake();
        }

        if (GUILayout.Button("Generate Beams"))
        {
            generator.GenerateTrack();
        }

        DrawDefaultInspector();
    }
}

[Serializable]
public struct Rail
{
    public SplinePoint splinePoint;
    public GameObject wood1;
    public GameObject wood2;
    public GameObject crossBeam;

    public Rail(SplinePoint sp, GameObject w1, GameObject w2, GameObject crossBeam)
    {
        splinePoint = sp;
        wood1 = w1;
        wood2 = w2;
        this.crossBeam = crossBeam;
    }

    internal void SetDisplacement(float outer, SplinePoint next)
    {
        Vector3 p1 = splinePoint.left * outer + splinePoint.point;
        Vector3 p2 = splinePoint.left * -outer + splinePoint.point;
        Vector3 p3 = next.left * outer + next.point;
        Vector3 p4 = next.left * -outer + next.point;

        Vector3 sp1 = (p3 - p1) / 2 + p1;
        Vector3 sp2 = (p4 - p2) / 2 + p2;

        wood1.transform.position = sp1;
        wood2.transform.position = sp2;

        if (crossBeam != null)
        {
            crossBeam.transform.position = splinePoint.point;
        }
    }

    internal void SetScale(SplinePoint next, Vector3 scale, Vector3 crossScale, float outer)
    {
        Vector3 z = scale;
        z.z = scale.z * (Vector3.Distance(splinePoint.GetSidePoint(outer), next.GetSidePoint(outer)) / 6f);
        wood1.transform.localScale = z;

        z.z = scale.z * (Vector3.Distance(splinePoint.GetSidePoint(-outer), next.GetSidePoint(-outer)) / 6f);
        wood2.transform.localScale = z;

        if (crossBeam != null)
        {
            crossBeam.transform.localScale = crossScale;
        }
    }
}
