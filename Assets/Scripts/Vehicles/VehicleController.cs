using UnityEngine;

public sealed class VehicleController : MonoBehaviour
{
    [SerializeField] private VehicleDefinition definition;
    [SerializeField] private float currentSpeed;
    [SerializeField, Range(0f, 1f)] private float damage;

    public float CurrentSpeed => currentSpeed;
    public float Damage => damage;

    public void Initialize(VehicleDefinition vehicleDefinition)
    {
        definition = vehicleDefinition;
    }

    public void Drive(float throttle, float steering, float deltaSeconds)
    {
        if (definition == null)
        {
            return;
        }

        float targetSpeed = Mathf.Clamp(throttle, -1f, 1f) * definition.maxSpeed * (1f - damage * 0.5f);
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, definition.acceleration * deltaSeconds);
        transform.position += transform.forward * currentSpeed * deltaSeconds;
        transform.Rotate(0f, steering * definition.handling * 60f * deltaSeconds * Mathf.Sign(currentSpeed), 0f);
    }

    public void ApplyDamage(float amount)
    {
        damage = Mathf.Clamp01(damage + Mathf.Max(0f, amount));
    }

    public void Repair()
    {
        damage = 0f;
    }
}
