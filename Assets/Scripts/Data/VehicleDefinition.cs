using UnityEngine;

[CreateAssetMenu(menuName = "Costa Salvaje/Datos/Vehículo", fileName = "VehicleDefinition")]
public sealed class VehicleDefinition : ScriptableObject
{
    public string displayName = "Vehículo básico";
    [Min(1f)] public float maxSpeed = 30f;
    [Min(0f)] public float acceleration = 10f;
    [Range(0f, 1f)] public float handling = 0.5f;
}
