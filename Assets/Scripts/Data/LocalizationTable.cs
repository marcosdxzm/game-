using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Costa Salvaje/Localización/Tabla de texto", fileName = "LocalizationTable")]
public sealed class LocalizationTable : ScriptableObject
{
    [Serializable]
    public sealed class Entry
    {
        public string key;
        public string value;
    }

    public List<Entry> entries = new List<Entry>();
}
