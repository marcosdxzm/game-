using UnityEngine;

public sealed class GameBootstrap : MonoBehaviour
{
    [SerializeField] private WantedTuning wantedTuning;
    [SerializeField] private LocalizationTable localizationTable;
    [SerializeField] private NPCPersonality npcPersonality;
    [SerializeField] private NPCRoutine npcRoutine;
    [SerializeField] private CrimeDefinition crimeDefinition;
    [SerializeField] private MissionDefinition missionDefinition;
    [SerializeField] private WorldChunkDefinition[] worldChunks;
    [SerializeField] private PlayerController playerController;
    [SerializeField, Min(0)] private int npcCount = 12;
    [SerializeField] private bool createEmptyPlayerRoot = true;
    [SerializeField] private bool createNpcDebugVisuals = true;
    [SerializeField] private bool useDefaultPlayerStart = true;
    [SerializeField] private Vector3 defaultPlayerStart = new Vector3(0f, 25f, -450f);

    private CrimeAlarm crimeAlarm;
    private CctvCamera cctvCamera;

    public EventBus Events { get; private set; }
    public GameClock Clock { get; private set; }
    public LocalizationService Localization { get; private set; }
    public WantedSystem Wanted { get; private set; }
    public PoliceDirector Police { get; private set; }
    public NPCManager Npcs { get; private set; }
    public EconomyManager Economy { get; private set; }
    public MissionManager Missions { get; private set; }
    public VehicleManager Vehicles { get; private set; }
    public WorldStreamer World { get; private set; }

    private void Awake()
    {
        Events = new EventBus();
        Clock = new GameClock();
        Localization = new LocalizationService();
        wantedTuning = ResolveData(wantedTuning, "Data/WantedTuning");
        localizationTable = ResolveData(localizationTable, "Data/LocalizationTable");
        npcPersonality = ResolveData(npcPersonality, "Data/NPCPersonality");
        npcRoutine = ResolveData(npcRoutine, "Data/NPCRoutine");
        crimeDefinition = ResolveData(crimeDefinition, "Data/CrimeDefinition");
        missionDefinition = ResolveData(missionDefinition, "Data/MissionDefinition");
        Localization.LoadTable(localizationTable);

        Wanted = new WantedSystem(Events, Clock, wantedTuning, Localization);
        Police = new PoliceDirector(Events, wantedTuning, Localization);
        Economy = new EconomyManager(Events);
        Missions = new MissionManager(Events, Economy);
        Missions.RegisterMission(missionDefinition);
        Vehicles = new VehicleManager();
        World = new WorldStreamer();
        if (worldChunks != null)
        {
            foreach (WorldChunkDefinition chunk in worldChunks)
            {
                World.RegisterChunk(chunk);
            }
        }

        ResolvePlayer();
        CreateEvidenceSources();
        Npcs = new NPCManager(Events, Wanted, Clock, Localization);
        if (playerController != null)
        {
            Npcs.Spawn(npcCount, playerController.transform.position, npcPersonality, npcRoutine, playerController.transform, createNpcDebugVisuals);
        }

        CreateHUD();
    }

    private void Update()
    {
        float delta = Time.deltaTime;
        Clock.Advance(delta);
        Wanted.Tick(delta);
        Police.Tick(delta);
        Npcs.Tick(delta);
        if (playerController != null)
        {
            World.Tick(playerController.transform.position);
            HandleDebugInput();
        }
    }

    private void OnDestroy()
    {
        Npcs?.Dispose();
        Police?.Dispose();
        World?.Dispose();
        Events?.Clear();
    }

    private T ResolveData<T>(T assigned, string resourcePath) where T : ScriptableObject
    {
        if (assigned != null)
        {
            return assigned;
        }

        T loaded = Resources.Load<T>(resourcePath);
        return loaded != null ? loaded : ScriptableObject.CreateInstance<T>();
    }

    private void ResolvePlayer()
    {
        if (playerController == null)
        {
            playerController = FindFirstObjectByType<PlayerController>();
        }
        if (playerController == null && createEmptyPlayerRoot)
        {
            GameObject playerObject = new GameObject("PlayerRoot");
            playerController = playerObject.AddComponent<PlayerController>();
        }
        if (playerController == null)
        {
            return;
        }

        if (useDefaultPlayerStart)
        {
            playerController.transform.position = defaultPlayerStart;
        }

        Camera camera = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
        if (camera == null)
        {
            GameObject cameraObject = new GameObject("Camera");
            camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
        }

        PlayerCameraRig cameraRig = camera.GetComponent<PlayerCameraRig>();
        if (cameraRig == null)
        {
            cameraRig = camera.gameObject.AddComponent<PlayerCameraRig>();
        }
        cameraRig.Configure(playerController.transform);
        playerController.SetCamera(camera.transform);
    }

    private void CreateEvidenceSources()
    {
        if (playerController == null)
        {
            return;
        }

        GameObject alarmObject = new GameObject("CrimeAlarm");
        alarmObject.transform.position = playerController.transform.position;
        crimeAlarm = alarmObject.AddComponent<CrimeAlarm>();
        crimeAlarm.Initialize(Wanted);

        GameObject cameraObject = new GameObject("CCTV");
        cameraObject.transform.position = playerController.transform.position + new Vector3(0f, 3f, -5f);
        cameraObject.transform.LookAt(playerController.transform);
        cctvCamera = cameraObject.AddComponent<CctvCamera>();
        cctvCamera.Initialize(Wanted);
    }

    private void CreateHUD()
    {
        GameObject hudObject = new GameObject("HUD");
        GameHUD hud = hudObject.AddComponent<GameHUD>();
        hud.Configure(Events, Wanted, Economy, Localization);
    }

    private void HandleDebugInput()
    {
        if (Input.GetKeyDown(KeyCode.C) && crimeDefinition != null)
        {
            SuspectDescription description = new SuspectDescription
            {
                clothing = "Ropa clara",
                onFoot = true,
                suspectCount = 1
            };
            Wanted.CommitCrime(crimeDefinition, playerController.transform.position, description);
        }

        if (Input.GetKeyDown(KeyCode.X) && crimeDefinition != null && crimeAlarm != null)
        {
            SuspectDescription description = new SuspectDescription { onFoot = true };
            crimeAlarm.Trigger(crimeDefinition, playerController.transform.position, description);
        }

        if (Input.GetKeyDown(KeyCode.V) && crimeDefinition != null && cctvCamera != null)
        {
            SuspectDescription description = new SuspectDescription { onFoot = true };
            cctvCamera.Record(crimeDefinition, playerController.transform.position, description);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Wanted.ClearWanted();
        }
    }
}
