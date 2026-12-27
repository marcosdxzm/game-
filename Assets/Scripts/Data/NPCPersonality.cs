using UnityEngine;

[CreateAssetMenu(menuName = "Costa Salvaje/Datos/Personalidad NPC", fileName = "NPCPersonality")]
public sealed class NPCPersonality : ScriptableObject
{
    [Range(0f, 1f)] public float aggression;
    [Range(0f, 1f)] public float fear = 0.5f;
    [Range(0f, 1f)] public float curiosity = 0.5f;
    [Range(0f, 1f)] public float helpfulness = 0.5f;
    [Range(0f, 1f)] public float criminalTendency;
}
