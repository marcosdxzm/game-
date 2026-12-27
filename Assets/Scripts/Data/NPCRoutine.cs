using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class NPCRoutineEntry
{
    [Range(0, 23)] public int hour;
    public Vector3 location;
    public string activity = "Rutina";
}

[CreateAssetMenu(menuName = "Costa Salvaje/Datos/Rutina NPC", fileName = "NPCRoutine")]
public sealed class NPCRoutine : ScriptableObject
{
    public List<NPCRoutineEntry> entries = new List<NPCRoutineEntry>();

    public NPCRoutineEntry GetEntry(float hour)
    {
        if (entries == null || entries.Count == 0)
        {
            return null;
        }

        NPCRoutineEntry selected = null;
        foreach (NPCRoutineEntry entry in entries)
        {
            if (entry.hour <= hour && (selected == null || entry.hour >= selected.hour))
            {
                selected = entry;
            }
        }

        if (selected != null)
        {
            return selected;
        }

        foreach (NPCRoutineEntry entry in entries)
        {
            if (selected == null || entry.hour > selected.hour)
            {
                selected = entry;
            }
        }

        return selected;
    }
}
