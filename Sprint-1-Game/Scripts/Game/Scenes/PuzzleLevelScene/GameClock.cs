using System;

public class GameClock
{
    private int MsClock = 0;
    public string FormattedClock {get; private set;}
    public void Update(int dtMs)
    {
        MsClock += dtMs;
        TimeSpan formattedClock = TimeSpan.FromMilliseconds(MsClock);
        FormattedClock = $"{formattedClock:hh\\:mm\\:ss}";
    }
    
            
}