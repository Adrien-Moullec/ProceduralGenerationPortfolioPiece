using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.MPE;
using sc.terrain.proceduralpainter;

namespace MeshGeneration
{
    public class TerrainMeshManager : MonoBehaviour
    {
        
        #region Variables

        [Header("Player Settings")]
        [SerializeField] Transform player;
        [SerializeField] float LODDistance = 500f;

        [Header("Terrain Chunk Settings")]
        [SerializeField] TerrainChunk baseChunkObject;
        [SerializeField, Range(10, 500)] public int heightmapResolution = 129;
        [SerializeField] public int chunkLength = 200;
        [SerializeField] public float heightMultiplier = 50f;
        [SerializeField, Range(0, 5)] int dimensions = 2;

        [Space]
        [Header("Layer Options")]
        [SerializeField] public List<TerrainLayer> terrainLayers;

        [Header("Noise")]
        [SerializeField] public NoiseTextureSamples noiseSamples;

        [SerializeField] List<TerrainChunk> chunks = new();

        Vector3 centreCoord;
        Vector3 lastCentreCoord;
        [SerializeField] List<RenderTerrainPoints> renderTerrainPoints = new();
        List<Vector3> points = new();
        const float smallNumber = 0.001f;

        #endregion

        #region Setup
        public void Start()
        {
            chunks.RemoveAll(x => x == null);

            for (int x = -dimensions; x <= dimensions; x++)
            {
                for (int z = -dimensions; z <= dimensions; z++)
                {
                    GenerateTerrain(new Vector2Int(x, z));
                }
            }
        }
        private void Update()
        {
            UpdateCentreCoord();
        }
        void UpdateCentreCoord()
        {
            if (!player) return;

            centreCoord = new Vector3(
                (Mathf.Floor(player.position.x / chunkLength) + 0.5f) * chunkLength,
                0,
                (Mathf.Floor(player.position.z / chunkLength) + 0.5f) * chunkLength
            );

            if (centreCoord == lastCentreCoord) return;
            lastCentreCoord = centreCoord;
            SetLoadPoints();
        }
        private void SetLoadPoints()
        {
            RenderTerrainPoints rtp;
            for (int i = 0; i < renderTerrainPoints.Count; i++)
            {
                rtp = renderTerrainPoints[i];
                rtp.points = OuterPoints.GetStepPoints(centreCoord, chunkLength, rtp.pointStep);
            }
        }
        private void OnDrawGizmos()
        {
            UpdateCentreCoord();
            Gizmos.color = Color.green;
            Gizmos.DrawCube(centreCoord + (Vector3.up * 20), Vector3.one * 10);
            foreach (var rp in renderTerrainPoints)
            {
                foreach (var p in rp.points)
                    Gizmos.DrawCube(p + (Vector3.up * 20), Vector3.one * 10);
            }

        }
        #endregion

        #region Terrain Generation

        TerrainChunk GenerateTerrain(Vector2Int coordinate)
        {
            TerrainChunk chunk;

            if (!chunks.Any(c => c.Coordinates == coordinate))
            {
                chunk = Instantiate(baseChunkObject, transform);
                chunks.Add(chunk);
            }
            else
            {
                chunk = chunks.First(c => c.Coordinates == coordinate);
            }

            chunk.Coordinates = coordinate;
            chunk.SetHeightMap(this);
            GetComponent<TerrainPainter>().RepaintAll();

            return chunk;
        }
        #endregion

        public static Vector3 IntIDToWorldCoordinates(Vector2Int coordinates, int length)
        {
            return new Vector3(
                coordinates.x * length,
                0,
                coordinates.y * length
            );
        }
    }
    [CustomEditor(typeof(TerrainMeshManager))]
    public class TerrainMeshGeneratorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            TerrainMeshManager terrain = (TerrainMeshManager)target;

            if (GUILayout.Button("Generate terrain"))
            {
                terrain.Start();
            }

            DrawDefaultInspector();
        }
    }

}
