using UnityEngine;

public sealed class CrimeAlarm : MonoBehaviour
{
    [SerializeField] private float radius = 35f;

    private WantedSystem wanted;

    public void Initialize(WantedSystem wantedSystem)
    {
        wanted = wantedSystem;
    }

    public void Trigger(CrimeDefinition crime, Vector3 position, SuspectDescription description)
    {
        if (wanted == null || crime == null || !crime.canTriggerAlarm || Vector3.Distance(transform.position, position) > radius)
        {
            return;
        }

        wanted.ReportCrime(crime, position, description, new CrimeEvidence { AlarmTriggered = true });
    }
}
