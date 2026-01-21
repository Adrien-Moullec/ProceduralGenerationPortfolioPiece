using UnityEngine;


namespace MeshGeneration
{
    public class TerrainChunk : MonoBehaviour
    {
        public Vector2Int Coordinates;
        public Terrain terrain;
        public TerrainCollider terrainCollider;

        #region Height Map
        internal float[,] SetHeightMap(TerrainMeshManager tmm)
        {
            TerrainData terrainData = new TerrainData();
            terrainData.heightmapResolution = tmm.heightmapResolution;
            terrainData.size = new Vector3(
                tmm.chunkLength,
                tmm.heightMultiplier,
                tmm.chunkLength
            );
            float[,] heightmap = GenerateHeights(tmm, Coordinates);
            terrainData.SetHeights(0, 0, heightmap);

            terrain.terrainData = terrainData;
            terrainCollider.terrainData = terrainData;

            transform.position = TerrainMeshManager.IntIDToWorldCoordinates(Coordinates, tmm.chunkLength);
            return heightmap;
        }
        internal float[,] GenerateHeights(TerrainMeshManager tmm, Vector2Int coord)
        {
            float[,] heights = new float[tmm.heightmapResolution + 1, tmm.heightmapResolution + 1];
            float interval = (float)tmm.chunkLength / (tmm.heightmapResolution - 1);

            for (int x = 0; x <= tmm.heightmapResolution; x++)
            {
                for (int z = 0; z <= tmm.heightmapResolution; z++)
                {
                    float worldX = coord.x * tmm.chunkLength + x * interval;
                    float worldZ = coord.y * tmm.chunkLength + z * interval;
                    float noiseValue = tmm.noiseSamples.SampleNoiseList(worldX, worldZ);
                    
                    heights[z, x] = noiseValue;
                }
            }

            return heights;
        }
        #endregion

    }
}