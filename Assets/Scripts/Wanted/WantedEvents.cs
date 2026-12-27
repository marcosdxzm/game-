using System.Collections.Generic;
using UnityEngine;

public sealed class CrimeCommittedEvent
{
    public CrimeCommittedEvent(string crimeId, CrimeDefinition crime, Vector3 position, SuspectDescription description)
    {
        CrimeId = crimeId;
        Crime = crime;
        Position = position;
        Description = description.Clone();
    }

    public string CrimeId { get; }
    public CrimeDefinition Crime { get; }
    public Vector3 Position { get; }
    public SuspectDescription Description { get; }
}

public sealed class CrimeReportedEvent
{
    public CrimeReportedEvent(CrimeReport report)
    {
        Report = report;
    }

    public CrimeReport Report { get; }
}

public sealed class WantedChangedEvent
{
    public WantedChangedEvent(int previousStars, int currentStars, float heatPoints)
    {
        PreviousStars = previousStars;
        CurrentStars = currentStars;
        HeatPoints = heatPoints;
    }

    public int PreviousStars { get; }
    public int CurrentStars { get; }
    public float HeatPoints { get; }
}

public sealed class SuspectDescriptionChangedEvent
{
    public SuspectDescriptionChangedEvent(SuspectDescription description)
    {
        Description = description.Clone();
    }

    public SuspectDescription Description { get; }
}

public sealed class HotZonesChangedEvent
{
    public HotZonesChangedEvent(IReadOnlyList<HotZone> hotZones)
    {
        HotZones = hotZones;
    }

    public IReadOnlyList<HotZone> HotZones { get; }
}

public sealed class PoliceDispatchRequestedEvent
{
    public PoliceDispatchRequestedEvent(int stars, Vector3 position, SuspectDescription description)
    {
        Stars = stars;
        Position = position;
        Description = description.Clone();
    }

    public int Stars { get; }
    public Vector3 Position { get; }
    public SuspectDescription Description { get; }
}

public sealed class RadioMessageEvent
{
    public RadioMessageEvent(string text, float durationSeconds = 5f)
    {
        Text = text;
        DurationSeconds = durationSeconds;
    }

    public string Text { get; }
    public float DurationSeconds { get; }
}

public sealed class NpcDialogueEvent
{
    public NpcDialogueEvent(string npcId, string text, float durationSeconds = 4f)
    {
        NpcId = npcId;
        Text = text;
        DurationSeconds = durationSeconds;
    }

    public string NpcId { get; }
    public string Text { get; }
    public float DurationSeconds { get; }
}
