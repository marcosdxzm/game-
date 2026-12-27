using UnityEngine;

[CreateAssetMenu(menuName = "Costa Salvaje/Mundo/Chunk", fileName = "WorldChunkDefinition")]
public sealed class WorldChunkDefinition : ScriptableObject
{
    public string sceneName = "Chunk";
    public Vector3 center;
    [Min(1f)] public float loadDistance = 250f;
    [Min(1f)] public float unloadDistance = 350f;
}
