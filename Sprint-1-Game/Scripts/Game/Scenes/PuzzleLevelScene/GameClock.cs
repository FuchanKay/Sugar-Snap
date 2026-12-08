using System;

public class GameClock
{
    private int MsClock = 0;
    private TimeSpan FormattedClock;
    public string ClockString => $"{FormattedClock:hh\\:mm\\:ss}";
    public void Update(int dtMs)
    {
        MsClock += dtMs;
        FormattedClock = TimeSpan.FromMilliseconds(MsClock);
    }
    
            
}