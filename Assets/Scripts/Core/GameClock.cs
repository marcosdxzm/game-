using System;

public sealed class GameClock
{
    private float daySeconds;

    public GameClock(float startHour = 8f, float dayLengthSeconds = 1440f)
    {
        if (dayLengthSeconds <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(dayLengthSeconds));
        }

        StartHour = startHour;
        DayLengthSeconds = dayLengthSeconds;
        Hour = startHour;
    }

    public float ElapsedSeconds { get; private set; }
    public float TimeScale { get; set; } = 1f;
    public float DayLengthSeconds { get; }
    public float StartHour { get; }
    public int Day { get; private set; } = 1;
    public float Hour { get; private set; }
    public float DayFraction => daySeconds / DayLengthSeconds;

    public void Advance(float deltaSeconds)
    {
        if (deltaSeconds <= 0f)
        {
            return;
        }

        float scaledDelta = deltaSeconds * TimeScale;
        ElapsedSeconds += scaledDelta;
        daySeconds += scaledDelta;

        while (daySeconds >= DayLengthSeconds)
        {
            daySeconds -= DayLengthSeconds;
            Day++;
        }

        Hour = (StartHour + (daySeconds / DayLengthSeconds) * 24f) % 24f;
    }
}
