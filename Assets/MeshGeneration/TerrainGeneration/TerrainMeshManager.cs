using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using sc.terrain.proceduralpainter;
using System.Collections;
using Unity.VisualScripting;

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
        [SerializeField, Range(20, 10000)] int LoadGap = 100;

        [Header("Noise")]
        [SerializeField] public NoiseTextureSamples noiseSamples;

        private List<TerrainChunk> chunks = new();
        List<Vector2Int> currentGeneratingCoordinates = new();

        Vector3 centreCoord;
        Vector3 lastCentreCoord;
        [SerializeField] List<RenderTerrainPoints> renderTerrainPoints = new();
        private TerrainPainter terrainPainter;

        #endregion

        #region Setup

        public void Start()
        {
            foreach (Transform child in transform)
                DestroyImmediate(child.gameObject);


            terrainPainter = GetComponent<TerrainPainter>();
            terrainPainter.RemoveNullTerrains();
            terrainPainter.SetTerrainLayers();
            chunks.Clear();

            Update();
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
            StartCoroutine(GenerateOnTerrainPoints());
        }

        private void SetLoadPoints()
        {
            foreach (var rtp in renderTerrainPoints)
            {
                rtp.points = OuterPoints.GetStepPoints(
                    rtp.loadPointStyle,
                    centreCoord,
                    chunkLength,
                    rtp.pointStep
                );
            }
        }
        private IEnumerator GenerateOnTerrainPoints()
        {

            yield return GenerateTerrain(new Vector2Int(
                Mathf.FloorToInt(player.position.x / chunkLength),
                Mathf.FloorToInt(player.position.z / chunkLength)
            ));
            foreach (var tp in renderTerrainPoints)
            {
                if (tp.loadOnPoint)
                    foreach (var p in tp.points)
                        yield return GenerateTerrain(new Vector2Int(
                            Mathf.FloorToInt(p.x / chunkLength),
                            Mathf.FloorToInt(p.z / chunkLength)
                        ));
                else
                {
                    foreach (var p in tp.points)
                        UnloadTerrain(new Vector2Int(
                            Mathf.FloorToInt(p.x / chunkLength),
                            Mathf.FloorToInt(p.z / chunkLength)
                        ));
                }
            }
        }

        private void OnDrawGizmos()
        {
            UpdateCentreCoord();

            Gizmos.color = Color.green;
            Gizmos.DrawCube(centreCoord + Vector3.up * 20, Vector3.one * 10);

            foreach (var rp in renderTerrainPoints)
            {
                foreach (var p in rp.points)
                    Gizmos.DrawCube(p + Vector3.up * 20, Vector3.one * 10);
            }
        }

        #endregion

        #region Terrain Generation

        void UnloadTerrain(Vector2Int coordinate) { 
            TerrainChunk existingChunk = GetChunk(coordinate);
            if (existingChunk != null) existingChunk.gameObject.SetActive(false);
        }

        IEnumerator GenerateTerrain(Vector2Int coordinate)
        {
            TerrainChunk existingChunk = GetChunk(coordinate);
            if (existingChunk != null) {
                yield break;
            }
            else if (currentGeneratingCoordinates.Contains(coordinate))
            {                
                yield break;
            }
            currentGeneratingCoordinates.Add(coordinate);

            TerrainChunk chunk = Instantiate(baseChunkObject, transform);
            chunk.transform.position = IntIDToWorldCoordinates(coordinate, chunkLength);
            chunk.Coordinates = coordinate;

            chunks.Add(chunk);

            yield return chunk.SetHeightMap(this, LoadGap);
            chunk.gameObject.SetActive(true);
            SetChunkNeighbours(coordinate, chunk);
            terrainPainter.AssignActiveTerrains();
            terrainPainter.RepaintAll();


            currentGeneratingCoordinates.Remove(coordinate);
        }

        private void SetChunkNeighbours(Vector2Int coord, TerrainChunk chunk)
        {
            TerrainChunk leftChunk = GetChunk(coord + Vector2Int.left);
            TerrainChunk rightChunk = GetChunk(coord + Vector2Int.right);
            TerrainChunk topChunk = GetChunk(coord + Vector2Int.up);
            TerrainChunk bottomChunk = GetChunk(coord + Vector2Int.down);
            chunk.terrain.SetNeighbors(
                GetChunk(coord + Vector2Int.left)?.terrain,
                GetChunk(coord + Vector2Int.right)?.terrain,
                GetChunk(coord + Vector2Int.up)?.terrain,
                GetChunk(coord + Vector2Int.down)?.terrain
            );
            chunk.terrain.Flush();
        }


        #endregion

        #region Helpers

        private TerrainChunk GetChunk(Vector2Int coordinate)
        {
            return chunks.Find(c => c.Coordinates == coordinate);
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
