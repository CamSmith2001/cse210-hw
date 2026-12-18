public class Swim : Activity
{
    private double _numOfLaps;

    public Swim(string activityType, float time, string date, double numOfLaps)
        : base(activityType, time, date)
    {
        _numOfLaps = numOfLaps;
    }

    public override double GetDistance()
    {
        return _numOfLaps * 50 / 1000 * 0.62;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetTime()) * 60;
    }

    public override double GetPace()
    {
        return 60 / GetSpeed();
    }
}