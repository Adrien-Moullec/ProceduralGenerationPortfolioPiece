using UnityEngine;

[RequireComponent(typeof(MeshFilter)),RequireComponent(typeof(Renderer))]
public class TerrainChunk : MonoBehaviour
{
    [SerializeField] public Vector2Int Coordinates;
    public MeshFilter meshFilter {get => GetComponent<MeshFilter>();}
}
