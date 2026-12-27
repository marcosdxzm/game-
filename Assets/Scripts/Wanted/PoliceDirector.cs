using System;
using System.Collections.Generic;
using UnityEngine;

public enum PoliceUnitType
{
    Patrol,
    Tactical,
    Air
}

public sealed class PoliceUnitState
{
    public PoliceUnitState(int id, PoliceUnitType type, Vector3 position, Vector3 target, float speed)
    {
        Id = id;
        Type = type;
        Position = position;
        Target = target;
        Speed = speed;
    }

    public int Id { get; }
    public PoliceUnitType Type { get; }
    public Vector3 Position { get; set; }
    public Vector3 Target { get; }
    public float Speed { get; }
}

public sealed class PoliceUnitsDispatchedEvent
{
    public PoliceUnitsDispatchedEvent(IReadOnlyList<PoliceUnitState> units)
    {
        Units = units;
    }

    public IReadOnlyList<PoliceUnitState> Units { get; }
}

public sealed class PoliceDirector : IDisposable
{
    private readonly EventBus eventBus;
    private readonly WantedTuning tuning;
    private readonly LocalizationService localization;
    private readonly List<PoliceUnitState> units = new List<PoliceUnitState>();
    private int nextUnitId;

    public PoliceDirector(EventBus eventBus, WantedTuning tuning, LocalizationService localization)
    {
        this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
        this.localization = localization ?? throw new ArgumentNullException(nameof(localization));
        eventBus.Subscribe<PoliceDispatchRequestedEvent>(OnDispatchRequested);
    }

    public IReadOnlyList<PoliceUnitState> Units => units;

    public void Tick(float deltaSeconds)
    {
        foreach (PoliceUnitState unit in units)
        {
            Vector3 direction = unit.Target - unit.Position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.25f)
            {
                unit.Position = Vector3.MoveTowards(unit.Position, unit.Target, unit.Speed * deltaSeconds);
            }
        }
    }

    public void Dispose()
    {
        eventBus.Unsubscribe<PoliceDispatchRequestedEvent>(OnDispatchRequested);
        units.Clear();
    }

    private void OnDispatchRequested(PoliceDispatchRequestedEvent eventData)
    {
        units.Clear();
        if (eventData.Stars <= 0)
        {
            PublishUnits();
            return;
        }

        AddUnits(PoliceUnitType.Patrol, tuning.GetPatrolCount(eventData.Stars), eventData.Position, 8f);
        AddUnits(PoliceUnitType.Tactical, tuning.GetTacticalCount(eventData.Stars), eventData.Position, 10f);
        AddUnits(PoliceUnitType.Air, tuning.GetAirCount(eventData.Stars), eventData.Position, 18f);
        PublishUnits();
        eventBus.Publish(new RadioMessageEvent(localization.T("radio.police.dispatch", eventData.Stars)));
        eventBus.Publish(new RadioMessageEvent(localization.T("radio.police.search")));
    }

    private void AddUnits(PoliceUnitType type, int count, Vector3 center, float speed)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = (360f / Mathf.Max(1, count)) * i * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (12f + i * 2f);
            Vector3 spawnPosition = center + offset;
            if (type == PoliceUnitType.Air)
            {
                spawnPosition.y += 35f;
            }

            units.Add(new PoliceUnitState(nextUnitId++, type, spawnPosition, center, speed));
        }
    }

    private void PublishUnits()
    {
        eventBus.Publish(new PoliceUnitsDispatchedEvent(units.ToArray()));
    }
}
