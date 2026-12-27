using System;
using System.Collections.Generic;

public enum MissionState
{
    Started,
    Completed
}

public sealed class MissionStateChangedEvent
{
    public MissionStateChangedEvent(MissionDefinition mission, MissionState state)
    {
        Mission = mission;
        State = state;
    }

    public MissionDefinition Mission { get; }
    public MissionState State { get; }
}

public sealed class MissionManager
{
    private readonly EventBus eventBus;
    private readonly EconomyManager economy;
    private readonly Dictionary<string, MissionDefinition> missions = new Dictionary<string, MissionDefinition>(StringComparer.Ordinal);
    private readonly HashSet<string> activeMissions = new HashSet<string>(StringComparer.Ordinal);
    private readonly HashSet<string> completedMissions = new HashSet<string>(StringComparer.Ordinal);

    public MissionManager(EventBus eventBus, EconomyManager economy)
    {
        this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        this.economy = economy ?? throw new ArgumentNullException(nameof(economy));
    }

    public void RegisterMission(MissionDefinition mission)
    {
        if (mission == null || string.IsNullOrWhiteSpace(mission.missionId))
        {
            return;
        }

        missions[mission.missionId] = mission;
    }

    public bool StartMission(string missionId)
    {
        if (!missions.TryGetValue(missionId, out MissionDefinition mission)
            || activeMissions.Contains(missionId)
            || completedMissions.Contains(missionId))
        {
            return false;
        }

        activeMissions.Add(missionId);
        eventBus.Publish(new MissionStateChangedEvent(mission, MissionState.Started));
        return true;
    }

    public bool CompleteMission(string missionId)
    {
        if (!activeMissions.Remove(missionId) || !missions.TryGetValue(missionId, out MissionDefinition mission))
        {
            return false;
        }

        completedMissions.Add(missionId);
        economy.AddMoney(mission.reward);
        eventBus.Publish(new MissionStateChangedEvent(mission, MissionState.Completed));
        return true;
    }
}
