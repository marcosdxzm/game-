using UnityEngine;

public sealed class GameHUD : MonoBehaviour
{
    private EventBus eventBus;
    private WantedSystem wanted;
    private EconomyManager economy;
    private LocalizationService localization;
    private string subtitle = string.Empty;
    private float subtitleUntil;

    public void Configure(EventBus eventBus, WantedSystem wanted, EconomyManager economy, LocalizationService localization)
    {
        this.eventBus = eventBus;
        this.wanted = wanted;
        this.economy = economy;
        this.localization = localization;
        eventBus.Subscribe<RadioMessageEvent>(OnRadioMessage);
        eventBus.Subscribe<NpcDialogueEvent>(OnNpcDialogue);
        eventBus.Subscribe<MissionStateChangedEvent>(OnMissionStateChanged);
    }

    private void OnGUI()
    {
        if (wanted == null || economy == null || localization == null)
        {
            return;
        }

        GUI.Box(new Rect(10f, 10f, 390f, 205f), GUIContent.none);
        GUI.Label(new Rect(20f, 20f, 360f, 24f), localization.T("hud.wanted", wanted.Stars));
        GUI.Label(new Rect(20f, 45f, 360f, 24f), localization.T("hud.heat", wanted.HeatPoints));
        GUI.Label(new Rect(20f, 70f, 360f, 24f), localization.T("hud.money", economy.Cash));
        GUI.Label(new Rect(20f, 95f, 360f, 24f), localization.T("hud.hotzones", wanted.HotZones.Count));

        SuspectDescription description = wanted.Description;
        if (!string.IsNullOrWhiteSpace(description.clothing))
        {
            GUI.Label(new Rect(20f, 120f, 360f, 24f), localization.T("hud.clothing", description.clothing));
        }
        if (!string.IsNullOrWhiteSpace(description.vehicle))
        {
            GUI.Label(new Rect(20f, 145f, 360f, 24f), localization.T("hud.vehicle", description.vehicle, description.vehicleColor));
        }
        if (!string.IsNullOrWhiteSpace(description.weapon))
        {
            GUI.Label(new Rect(20f, 170f, 360f, 24f), localization.T("hud.weapon", description.weapon));
        }

        GUI.Label(new Rect(20f, Screen.height - 80f, Screen.width - 40f, 24f), localization.T("hud.controls"));
        if (!string.IsNullOrEmpty(subtitle) && Time.realtimeSinceStartup < subtitleUntil)
        {
            GUI.Box(new Rect(20f, Screen.height - 145f, Screen.width - 40f, 55f), GUIContent.none);
            GUI.Label(new Rect(30f, Screen.height - 135f, Screen.width - 60f, 40f), subtitle);
        }
    }

    private void OnDestroy()
    {
        if (eventBus == null)
        {
            return;
        }

        eventBus.Unsubscribe<RadioMessageEvent>(OnRadioMessage);
        eventBus.Unsubscribe<NpcDialogueEvent>(OnNpcDialogue);
        eventBus.Unsubscribe<MissionStateChangedEvent>(OnMissionStateChanged);
    }

    private void OnRadioMessage(RadioMessageEvent eventData)
    {
        ShowSubtitle(eventData.Text, eventData.DurationSeconds);
    }

    private void OnNpcDialogue(NpcDialogueEvent eventData)
    {
        ShowSubtitle(eventData.Text, eventData.DurationSeconds);
    }

    private void OnMissionStateChanged(MissionStateChangedEvent eventData)
    {
        string key = eventData.State == MissionState.Started ? "mission.started" : "mission.completed";
        ShowSubtitle(localization.T(key, eventData.Mission.title), 5f);
    }

    private void ShowSubtitle(string text, float durationSeconds)
    {
        subtitle = text;
        subtitleUntil = Time.realtimeSinceStartup + durationSeconds;
    }
}
