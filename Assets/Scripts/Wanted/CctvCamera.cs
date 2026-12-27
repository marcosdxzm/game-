using UnityEngine;

public sealed class CctvCamera : MonoBehaviour
{
    [SerializeField] private float viewDistance = 35f;
    [SerializeField] private float fieldOfView = 100f;

    private WantedSystem wanted;

    public void Initialize(WantedSystem wantedSystem)
    {
        wanted = wantedSystem;
    }

    public void Record(CrimeDefinition crime, Vector3 position, SuspectDescription description)
    {
        if (wanted == null || crime == null || !crime.canBeRecordedByCctv)
        {
            return;
        }

        Vector3 direction = position - transform.position;
        if (direction.magnitude > viewDistance || Vector3.Angle(transform.forward, direction) > fieldOfView * 0.5f)
        {
            return;
        }

        wanted.ReportCrime(crime, position, description, new CrimeEvidence { CctvRecorded = true });
    }
}
