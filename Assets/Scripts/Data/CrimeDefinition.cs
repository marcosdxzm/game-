using UnityEngine;

[CreateAssetMenu(menuName = "Costa Salvaje/Datos/Delito", fileName = "CrimeDefinition")]
public sealed class CrimeDefinition : ScriptableObject
{
    public string crimeId = "delito_basico";
    public string displayName = "Delito básico";
    [Min(0f)] public float heatPoints = 30f;
    [Min(1f)] public float reportRadius = 30f;
    public bool canBeReportedByWitness = true;
    public bool canTriggerAlarm = true;
    public bool canBeRecordedByCctv = true;

    public bool HasValidEvidence(CrimeEvidence evidence)
    {
        if (evidence == null)
        {
            return false;
        }

        return (evidence.Witnessed && canBeReportedByWitness)
            || (evidence.AlarmTriggered && canTriggerAlarm)
            || (evidence.CctvRecorded && canBeRecordedByCctv);
    }
}
