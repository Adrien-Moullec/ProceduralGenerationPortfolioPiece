using System.Collections;
using UnityEngine;


namespace MeshGeneration
{
    public class TerrainChunk : MonoBehaviour
    {
        public Vector2Int Coordinates;
        public Terrain terrain;
        public TerrainCollider terrainCollider;

        #region Height Map
        internal IEnumerator SetHeightMap(TerrainMeshManager tmm, int loadGap)
        {
            TerrainData terrainData = new TerrainData();
            terrainData.heightmapResolution = tmm.heightmapResolution;
            terrainData.size = new Vector3(
                tmm.chunkLength,
                tmm.heightMultiplier,
                tmm.chunkLength
            );

            float[,] heights = new float[tmm.heightmapResolution + 1, tmm.heightmapResolution + 1];
            float interval = (float)tmm.chunkLength / (tmm.heightmapResolution - 1);

            for (int x = 0, gap = 0; x <= tmm.heightmapResolution; x++)
            {
                if (gap>loadGap) { yield return null; gap=0; }
                for (int z = 0; z <= tmm.heightmapResolution; z++, gap++)
                {
                    float worldX = Coordinates.x * tmm.chunkLength + x * interval;
                    float worldZ = Coordinates.y * tmm.chunkLength + z * interval;
                    float noiseValue = tmm.noiseSamples.SampleNoiseList(worldX, worldZ);
                    
                    heights[z, x] = noiseValue;
                }
            }

            terrainData.SetHeights(0, 0, heights);

            terrain.terrainData = terrainData;
            terrainCollider.terrainData = terrainData;

            transform.position = TerrainMeshManager.IntIDToWorldCoordinates(Coordinates, tmm.chunkLength);
        }
        #endregion

    }
}