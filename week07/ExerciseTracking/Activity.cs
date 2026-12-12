using System;

public abstract class Activity
{
    protected string _date;
    protected int _minutes;

    public Activity(string date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public int GetMinutes()
    {
        return _minutes;
    }
    public abstract double GetSpeed();
    public abstract double GetDistance();
    public abstract double GetPace();

    public string GetSummary()
    {
        return $"{_date} {this.GetType().Name} ({_minutes})- Distance {GetDistance()} km, Speed {GetSpeed()} kph, Pace: {GetPace()} min per kilometer";
    }
}