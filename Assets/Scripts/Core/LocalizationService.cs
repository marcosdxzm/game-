using System;
using System.Collections.Generic;
using System.Globalization;

public sealed class LocalizationService
{
    private readonly Dictionary<string, string> strings = new Dictionary<string, string>(StringComparer.Ordinal);

    public LocalizationService()
    {
        AddDefaults();
    }

    public string Locale => "es-419";

    public void LoadTable(LocalizationTable table)
    {
        if (table == null)
        {
            return;
        }

        foreach (LocalizationTable.Entry entry in table.entries)
        {
            if (entry != null && !string.IsNullOrWhiteSpace(entry.key) && !string.IsNullOrWhiteSpace(entry.value))
            {
                strings[entry.key] = entry.value;
            }
        }
    }

    public string T(string key, params object[] args)
    {
        if (!strings.TryGetValue(key, out string value))
        {
            value = "Texto no disponible";
        }

        if (args == null || args.Length == 0)
        {
            return value;
        }

        return string.Format(CultureInfo.GetCultureInfo("es-419"), value, args);
    }

    private void Add(string key, string value)
    {
        strings[key] = value;
    }

    private void AddDefaults()
    {
        Add("hud.wanted", "Nivel de búsqueda: {0}/5");
        Add("hud.heat", "Calor: {0:0}");
        Add("hud.money", "Dinero: ${0}");
        Add("hud.hotzones", "Zonas calientes: {0}");
        Add("hud.controls", "WASD: mover | C: simular delito | X: alarma | V: simular CCTV | R: reiniciar búsqueda");
        Add("hud.clothing", "Ropa: {0}");
        Add("hud.vehicle", "Vehículo: {0} {1}");
        Add("hud.weapon", "Arma: {0}");
        Add("hud.onfoot", "A pie");
        Add("hud.invehicle", "En vehículo");
        Add("hud.subtitle", "Subtítulo");
        Add("radio.witness", "Testigo: se ha reportado un delito.");
        Add("radio.alarm", "Alarma activada: posible delito reportado.");
        Add("radio.cctv", "CCTV: delito grabado en la zona.");
        Add("radio.police.dispatch", "Unidades policiales desplegadas. Nivel {0}.");
        Add("radio.police.search", "Buscar en la zona caliente.");
        Add("radio.police.clear", "La búsqueda ha terminado.");
        Add("npc.witness", "¡Eso es un delito! Voy a avisar.");
        Add("npc.flee", "¡Hay problemas, me voy!");
        Add("npc.confront", "¡No te acerques!");
        Add("npc.ambient", "Qué día tan caluroso.");
        Add("mission.started", "Misión iniciada: {0}");
        Add("mission.completed", "Misión completada: {0}");
        Add("phone.message", "Nuevo mensaje: {0}");
        Add("shop.greeting", "Bienvenido a la tienda.");
    }
}
