using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class NPCManager : IDisposable
{
    private readonly EventBus eventBus;
    private readonly WantedSystem wanted;
    private readonly GameClock clock;
    private readonly LocalizationService localization;
    private readonly List<NPCBrain> npcs = new List<NPCBrain>();
    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    public NPCManager(EventBus eventBus, WantedSystem wanted, GameClock clock, LocalizationService localization)
    {
        this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        this.wanted = wanted ?? throw new ArgumentNullException(nameof(wanted));
        this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
        this.localization = localization ?? throw new ArgumentNullException(nameof(localization));
        eventBus.Subscribe<CrimeCommittedEvent>(OnCrimeCommitted);
    }

    public IReadOnlyList<NPCBrain> Npcs => npcs;

    public void Spawn(int count, Vector3 center, NPCPersonality personality, NPCRoutine routine, Transform player, bool createDebugVisuals = true)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * 25f;
            Vector3 position = center + new Vector3(offset.x, 0f, offset.y);
            GameObject npcObject = createDebugVisuals
                ? GameObject.CreatePrimitive(PrimitiveType.Capsule)
                : new GameObject($"NPC_{i}");
            npcObject.name = $"NPC_{i}";
            npcObject.transform.position = position;
            NPCBrain brain = npcObject.AddComponent<NPCBrain>();
            brain.Initialize(personality, routine, wanted, clock, localization, eventBus, player, position);
            npcs.Add(brain);
            spawnedObjects.Add(npcObject);
        }
    }

    public void Tick(float deltaSeconds)
    {
        foreach (NPCBrain npc in npcs)
        {
            if (npc != null)
            {
                npc.Tick(deltaSeconds);
            }
        }
    }

    public void Dispose()
    {
        eventBus.Unsubscribe<CrimeCommittedEvent>(OnCrimeCommitted);
        foreach (GameObject npcObject in spawnedObjects)
        {
            if (npcObject != null)
            {
                UnityEngine.Object.Destroy(npcObject);
            }
        }

        spawnedObjects.Clear();
        npcs.Clear();
    }

    private void OnCrimeCommitted(CrimeCommittedEvent eventData)
    {
        foreach (NPCBrain npc in npcs.ToArray())
        {
            if (npc != null)
            {
                npc.TryWitness(eventData);
            }
        }
    }
}
