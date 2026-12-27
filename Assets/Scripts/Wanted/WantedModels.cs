using System;
using UnityEngine;

[Serializable]
public sealed class SuspectDescription
{
    public string clothing = string.Empty;
    public string vehicle = string.Empty;
    public string vehicleColor = string.Empty;
    public string weapon = string.Empty;
    public int suspectCount = 1;
    public bool onFoot = true;
    public bool hasCctvFootage;
    public Vector3 lastKnownPosition;
    public float lastSeenTime;

    public SuspectDescription Clone()
    {
        return (SuspectDescription)MemberwiseClone();
    }
}

public sealed class CrimeEvidence
{
    public bool Witnessed { get; set; }
    public bool AlarmTriggered { get; set; }
    public bool CctvRecorded { get; set; }
    public bool Any => Witnessed || AlarmTriggered || CctvRecorded;
}

public sealed class CrimeReport
{
    public CrimeReport(string crimeId, CrimeDefinition crime, Vector3 position, SuspectDescription description, CrimeEvidence evidence, float timestamp)
    {
        CrimeId = crimeId;
        Crime = crime;
        Position = position;
        Description = description.Clone();
        Evidence = evidence;
        Timestamp = timestamp;
    }

    public string CrimeId { get; }
    public CrimeDefinition Crime { get; }
    public Vector3 Position { get; }
    public SuspectDescription Description { get; }
    public CrimeEvidence Evidence { get; }
    public float Timestamp { get; }
}

public sealed class HotZone
{
    public HotZone(Vector3 center, float radius, float expiresAt, int stars)
    {
        Center = center;
        Radius = radius;
        ExpiresAt = expiresAt;
        Stars = stars;
    }

    public Vector3 Center { get; }
    public float Radius { get; }
    public float ExpiresAt { get; }
    public int Stars { get; }
    public bool IsExpired(float time) => time >= ExpiresAt;
}
