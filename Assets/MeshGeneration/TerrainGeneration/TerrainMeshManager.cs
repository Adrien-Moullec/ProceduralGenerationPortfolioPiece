using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine.UIElements;

namespace MeshGeneration
{
    public class TerrainMeshManager : MonoBehaviour
    {
        #region Variables
        //Player Settings
        [SerializeField] Transform player;
        [SerializeField] float LODDistance;

        //Terrain Settings
        [Space]
        [Header("Terrain Chunks")]
        [SerializeField] TerrainChunk baseChunkObject;
        [SerializeField, Range(0, 100)] int chunkLength = 20;
        [SerializeField, Range(0.1f, 100f)] float vertexDensity = 1;
        [SerializeField, Range(0, 100f)] float heightMultiplier = 2f;
        [SerializeField, Range(0, 5)] int dimensions;
        private float height { get => heightMultiplier; }

        [Space]
        [Header("Noise Options")]
        [SerializeField] NoiseTextureSamples noiseSamples;

        [Space]
        [Header("Textures and Colours")]

        //Private
        [SerializeField] List<TerrainChunk> chunks;
        Vector3 centreCoord = Vector3.zero;
        Vector3 lastCentreCoord = Vector3.zero;
        [SerializeField] List<RenderTerrainPoints> renderTerrainPoints = new();
        List<Vector3> points = new();
        #endregion

        #region Setup and Update
        public void Start()
        {
            chunks.RemoveAll(x => x==null);
            for (int i = -dimensions; i <= dimensions; i++)
            {
                for (int j = -dimensions; j <= dimensions; j++)
                {
                    GenerateTerrain(new Vector2Int(i, j));
                }
            }
        }

        private void Update()
        {
            PlayerDistanceRenderCalculations();
            SetupPoints();
        }

        void PlayerDistanceRenderCalculations()
        {            
            if (player==null) return;
            centreCoord = new Vector3(
                Mathf.Round(player.position.x / chunkLength) * chunkLength,
                Mathf.Round(player.position.y / chunkLength) * chunkLength,
                Mathf.Round(player.position.z / chunkLength) * chunkLength
            );
            if (lastCentreCoord == centreCoord) return;
            lastCentreCoord = centreCoord;
            SetupPoints();

        }

        public void SetupPoints()
        {
            foreach (var rp in renderTerrainPoints)
            {
                rp.points = OuterPoints.GetStepPoints(centreCoord, chunkLength, rp.pointStep);
                Debug.Log(rp.pointStep+": "+rp.points.Count);
            }            
        }

        private void OnDrawGizmos() {
            Gizmos.color = Color.green;
            Gizmos.DrawCube(centreCoord,Vector3.one*10);
            foreach (var rp in renderTerrainPoints)
            {
                Gizmos.color = Color.green;
                foreach (var p in rp.points)
                    Gizmos.DrawCube(p,Vector3.one*10);
            }
        }
        #endregion

        TerrainChunk GenerateTerrain(Vector2Int coordinate)
        {
            TerrainChunk terrainChunk;
            if (!chunks.Any(x => x.Coordinates == coordinate))
            {
                terrainChunk = Instantiate(baseChunkObject);
                chunks.Add(terrainChunk);
            }
            else
            {
                terrainChunk = chunks.First(x => x.Coordinates == coordinate);
            }
            terrainChunk.Coordinates = coordinate;

            MeshFilter meshFilter = terrainChunk.meshFilter;
            meshFilter.gameObject.SetActive(true);
            meshFilter.transform.parent = this.transform;
            Vector3 pos = IntIDToWorldCoordinates(coordinate, chunkLength);
            meshFilter.mesh = TerrainMeshGeneration.CreateChunkMesh(chunkLength, vertexDensity, height, pos, noiseSamples);
            meshFilter.transform.position = pos;

            return terrainChunk;
        }        

        #region Coordinate Functions
        public static Vector3 IntIDToWorldCoordinates(Vector2Int coordinates, int Length) =>
            new Vector3(
                coordinates.x * Length,
                0,
                coordinates.y * Length
            );
        #endregion
    }

    #region Custom Editor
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
    #endregion
}