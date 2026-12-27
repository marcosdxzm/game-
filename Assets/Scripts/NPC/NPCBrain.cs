using UnityEngine;

public enum NPCSimulationLod
{
    Full,
    Routine,
    Offline
}

public sealed class NPCBrain : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float perceptionRadius = 25f;
    [SerializeField] private float fieldOfView = 120f;
    [SerializeField] private float fullLodDistance = 40f;
    [SerializeField] private float routineLodDistance = 100f;
    [SerializeField] private LayerMask obstacleMask = ~0;

    private NPCPersonality personality;
    private NPCRoutine routine;
    private WantedSystem wanted;
    private GameClock clock;
    private LocalizationService localization;
    private EventBus eventBus;
    private Transform player;
    private Vector3 homePosition;
    private float nextDialogueTime;
    private float perceptionTimer;

    public NPCSimulationLod CurrentLod { get; private set; } = NPCSimulationLod.Offline;

    public void Initialize(
        NPCPersonality personality,
        NPCRoutine routine,
        WantedSystem wanted,
        GameClock clock,
        LocalizationService localization,
        EventBus eventBus,
        Transform player,
        Vector3 homePosition)
    {
        this.personality = personality;
        this.routine = routine;
        this.wanted = wanted;
        this.clock = clock;
        this.localization = localization;
        this.eventBus = eventBus;
        this.player = player;
        this.homePosition = homePosition;
        transform.position = homePosition;
    }

    public void Tick(float deltaSeconds)
    {
        if (wanted == null || clock == null)
        {
            return;
        }

        float distance = player != null ? Vector3.Distance(transform.position, player.position) : 0f;
        CurrentLod = distance <= fullLodDistance
            ? NPCSimulationLod.Full
            : distance <= routineLodDistance
                ? NPCSimulationLod.Routine
                : NPCSimulationLod.Offline;

        if (CurrentLod == NPCSimulationLod.Offline)
        {
            return;
        }

        MoveAlongRoutine(deltaSeconds, CurrentLod == NPCSimulationLod.Routine ? 0.25f : 1f);

        if (CurrentLod != NPCSimulationLod.Full)
        {
            return;
        }

        perceptionTimer -= deltaSeconds;
        if (perceptionTimer <= 0f)
        {
            perceptionTimer = 0.25f;
            ReactToWantedPlayer();
        }
    }

    public bool TryWitness(CrimeCommittedEvent crime)
    {
        if (crime == null || crime.Crime == null || wanted == null)
        {
            return false;
        }

        float distance = Vector3.Distance(transform.position, crime.Position);
        if (distance > crime.Crime.reportRadius || distance > perceptionRadius || !CanSee(crime.Position))
        {
            return false;
        }

        bool reported = wanted.ReportCrime(
            crime.CrimeId,
            crime.Crime,
            crime.Position,
            crime.Description,
            new CrimeEvidence { Witnessed = true });

        if (reported)
        {
            Say("npc.witness");
        }

        return reported;
    }

    private void MoveAlongRoutine(float deltaSeconds, float speedMultiplier)
    {
        Vector3 target = homePosition;
        if (routine != null)
        {
            NPCRoutineEntry entry = routine.GetEntry(clock.Hour);
            if (entry != null)
            {
                target = entry.location;
            }
        }

        target.y = transform.position.y;
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.25f)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * speedMultiplier * deltaSeconds);
        Quaternion rotation = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 5f * deltaSeconds);
    }

    private void ReactToWantedPlayer()
    {
        if (player == null || wanted.Stars <= 0 || !CanSee(player.position) || clock.ElapsedSeconds < nextDialogueTime)
        {
            return;
        }

        nextDialogueTime = clock.ElapsedSeconds + 8f;
        if (personality != null && personality.fear >= personality.aggression)
        {
            Say("npc.flee");
        }
        else
        {
            Say("npc.confront");
        }
    }

    private bool CanSee(Vector3 target)
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 targetPoint = target + Vector3.up * 1.5f;
        Vector3 direction = targetPoint - origin;
        float distance = direction.magnitude;
        if (distance < 0.01f)
        {
            return true;
        }

        direction /= distance;
        if (Vector3.Angle(transform.forward, direction) > fieldOfView * 0.5f)
        {
            return false;
        }

        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player || hit.transform == transform || hit.distance >= distance - 0.5f;
        }

        return true;
    }

    private void Say(string key)
    {
        if (eventBus != null && localization != null)
        {
            eventBus.Publish(new NpcDialogueEvent(name, localization.T(key)));
        }
    }
}
