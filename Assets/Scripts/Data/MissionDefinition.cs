using UnityEngine;

[CreateAssetMenu(menuName = "Costa Salvaje/Datos/Misión", fileName = "MissionDefinition")]
public sealed class MissionDefinition : ScriptableObject
{
    public string missionId = "mision_basica";
    public string title = "Misión básica";
    [TextArea] public string description = "Describe la misión.";
    [Min(0)] public int reward = 100;
}
