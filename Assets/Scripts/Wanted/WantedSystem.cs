using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class WantedSystem
{
    private readonly EventBus eventBus;
    private readonly GameClock clock;
    private readonly WantedTuning tuning;
    private readonly LocalizationService localization;
    private readonly List<HotZone> hotZones = new List<HotZone>();
    private readonly HashSet<string> reportedCrimeIds = new HashSet<string>(StringComparer.Ordinal);
    private SuspectDescription description = new SuspectDescription();
    private float lastReportTime = -1000f;
    private float lastVisualContactTime = -1000f;
    private Vector3 lastKnownPosition;

    public WantedSystem(EventBus eventBus, GameClock clock, WantedTuning tuning, LocalizationService localization)
    {
        this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
        this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
        this.localization = localization ?? throw new ArgumentNullException(nameof(localization));
    }

    public int Stars { get; private set; }
    public float HeatPoints { get; private set; }
    public SuspectDescription Description => description.Clone();
    public IReadOnlyList<HotZone> HotZones => hotZones;

    public void CommitCrime(CrimeDefinition crime, Vector3 position, SuspectDescription suspectDescription)
    {
        if (crime == null)
        {
            return;
        }

        string crimeId = Guid.NewGuid().ToString("N");
        SuspectDescription snapshot = suspectDescription?.Clone() ?? new SuspectDescription();
        eventBus.Publish(new CrimeCommittedEvent(crimeId, crime, position, snapshot));
    }

    public bool ReportCrime(CrimeDefinition crime, Vector3 position, SuspectDescription suspectDescription, CrimeEvidence evidence)
    {
        return ReportCrime(Guid.NewGuid().ToString("N"), crime, position, suspectDescription, evidence);
    }

    public bool ReportCrime(string crimeId, CrimeDefinition crime, Vector3 position, SuspectDescription suspectDescription, CrimeEvidence evidence)
    {
        if (crime == null || !crime.HasValidEvidence(evidence) || string.IsNullOrEmpty(crimeId) || reportedCrimeIds.Contains(crimeId))
        {
            return false;
        }

        reportedCrimeIds.Add(crimeId);
        SuspectDescription snapshot = suspectDescription?.Clone() ?? new SuspectDescription();
        snapshot.lastKnownPosition = position;
        snapshot.lastSeenTime = clock.ElapsedSeconds;
        snapshot.hasCctvFootage |= evidence.CctvRecorded;
        description = snapshot;
        lastKnownPosition = position;
        lastReportTime = clock.ElapsedSeconds;
        HeatPoints += Mathf.Max(0f, crime.heatPoints);

        int previousStars = Stars;
        Stars = tuning.GetStarLevel(HeatPoints);
        AddOrUpdateHotZone(position);

        CrimeReport report = new CrimeReport(crimeId, crime, position, snapshot, evidence, clock.ElapsedSeconds);
        eventBus.Publish(new CrimeReportedEvent(report));
        eventBus.Publish(new SuspectDescriptionChangedEvent(description));
        eventBus.Publish(new WantedChangedEvent(previousStars, Stars, HeatPoints));
        eventBus.Publish(new HotZonesChangedEvent(hotZones));
        string radioKey = evidence.CctvRecorded ? "radio.cctv" : evidence.AlarmTriggered ? "radio.alarm" : "radio.witness";
        eventBus.Publish(new RadioMessageEvent(localization.T(radioKey)));

        if (Stars > 0)
        {
            eventBus.Publish(new PoliceDispatchRequestedEvent(Stars, position, description));
        }

        return true;
    }

    public void ReportVisualContact(Vector3 position, SuspectDescription suspectDescription)
    {
        lastVisualContactTime = clock.ElapsedSeconds;
        lastKnownPosition = position;
        if (suspectDescription != null)
        {
            description = suspectDescription.Clone();
            description.lastKnownPosition = position;
            description.lastSeenTime = clock.ElapsedSeconds;
            eventBus.Publish(new SuspectDescriptionChangedEvent(description));
        }
    }

    public void UpdateDescription(SuspectDescription suspectDescription)
    {
        description = suspectDescription?.Clone() ?? new SuspectDescription();
        description.lastKnownPosition = lastKnownPosition;
        eventBus.Publish(new SuspectDescriptionChangedEvent(description));
    }

    public void Tick(float deltaSeconds)
    {
        float now = clock.ElapsedSeconds;
        bool zonesChanged = hotZones.RemoveAll(zone => zone.IsExpired(now)) > 0;
        if (zonesChanged)
        {
            eventBus.Publish(new HotZonesChangedEvent(hotZones));
        }

        bool canDecay = HeatPoints > 0f
            && now - lastReportTime >= tuning.decayDelaySeconds
            && now - lastVisualContactTime >= tuning.decayDelaySeconds;
        if (!canDecay)
        {
            return;
        }

        int previousStars = Stars;
        HeatPoints = Mathf.Max(0f, HeatPoints - tuning.decayPointsPerSecond * deltaSeconds);
        Stars = tuning.GetStarLevel(HeatPoints);

        if (previousStars != Stars)
        {
            eventBus.Publish(new WantedChangedEvent(previousStars, Stars, HeatPoints));
            if (Stars > 0)
            {
                eventBus.Publish(new PoliceDispatchRequestedEvent(Stars, lastKnownPosition, description));
            }
            else
            {
                eventBus.Publish(new PoliceDispatchRequestedEvent(0, lastKnownPosition, description));
                eventBus.Publish(new RadioMessageEvent(localization.T("radio.police.clear")));
            }
        }
    }

    public void ClearWanted()
    {
        int previousStars = Stars;
        HeatPoints = 0f;
        Stars = 0;
        hotZones.Clear();
        reportedCrimeIds.Clear();
        lastReportTime = -1000f;
        lastVisualContactTime = -1000f;
        eventBus.Publish(new WantedChangedEvent(previousStars, 0, 0f));
        eventBus.Publish(new HotZonesChangedEvent(hotZones));
        eventBus.Publish(new PoliceDispatchRequestedEvent(0, lastKnownPosition, description));
    }

    private void AddOrUpdateHotZone(Vector3 position)
    {
        hotZones.RemoveAll(zone => Vector3.Distance(zone.Center, position) < 0.1f);
        float radius = tuning.hotZoneRadius + Stars * tuning.hotZoneRadius * 0.25f;
        hotZones.Add(new HotZone(position, radius, clock.ElapsedSeconds + tuning.hotZoneDurationSeconds, Stars));
    }
}
