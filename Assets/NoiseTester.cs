using UnityEngine;
using UnityEditor;
public class NoiseTester : MonoBehaviour
{
    [SerializeField] Vector2 PerlinInput;
    public void Test()
    {
        NoiseGeneration.Perlin2D(PerlinInput);
    }
}


[CustomEditor(typeof(NoiseTester))]
public class NoiseTesterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        NoiseTester noiseTester = (NoiseTester)target;
        DrawDefaultInspector();
        if (GUILayout.Button("Test"))
        {
            noiseTester.Test();
        }
    }
}