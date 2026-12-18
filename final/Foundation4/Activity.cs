using System.ComponentModel;

public class Activity
{
    private string _activityType;
    private double _time;
    private string _date;

    public Activity(string activityType, double time, string date)
    {
        _activityType = activityType;
        _time = time;
        _date = date;
    }

    public string GetSummary()
    {
        return $"{_date} {_activityType} ({_time} min)- Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace: {GetPace():F2} min per mile";
    }

    public double GetTime()
    {
        return _time;
    }

    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

}