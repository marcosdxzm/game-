using UnityEngine;

[CreateAssetMenu(menuName = "Costa Salvaje/Datos/Ajustes de búsqueda", fileName = "WantedTuning")]
public sealed class WantedTuning : ScriptableObject
{
    [Range(1, 5)] public int maxStars = 5;
    public float[] starThresholds = { 0f, 30f, 80f, 150f, 240f, 350f };
    [Min(0f)] public float decayDelaySeconds = 20f;
    [Min(0f)] public float decayPointsPerSecond = 3f;
    [Min(1f)] public float hotZoneDurationSeconds = 90f;
    [Min(1f)] public float hotZoneRadius = 35f;
    public int[] patrolUnitsPerStar = { 0, 2, 4, 6, 8, 10 };
    public int[] tacticalUnitsPerStar = { 0, 0, 1, 2, 4, 6 };
    public int[] airUnitsPerStar = { 0, 0, 0, 0, 1, 2 };

    public int GetStarLevel(float heatPoints)
    {
        if (starThresholds == null || starThresholds.Length == 0)
        {
            return 0;
        }

        int stars = 0;
        int limit = Mathf.Min(Mathf.Clamp(maxStars, 1, 5), starThresholds.Length - 1);
        for (int i = 1; i <= limit; i++)
        {
            if (heatPoints >= starThresholds[i])
            {
                stars = i;
            }
        }

        return stars;
    }

    public int GetPatrolCount(int stars) => GetCount(patrolUnitsPerStar, stars);
    public int GetTacticalCount(int stars) => GetCount(tacticalUnitsPerStar, stars);
    public int GetAirCount(int stars) => GetCount(airUnitsPerStar, stars);

    private static int GetCount(int[] values, int stars)
    {
        if (values == null || stars < 0 || stars >= values.Length)
        {
            return 0;
        }

        return Mathf.Max(0, values[stars]);
    }
}
