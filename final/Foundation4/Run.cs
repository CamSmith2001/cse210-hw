public class Run : Activity
{
    private double _distance;

    public Run(string activityType, double time, string date, double distance)
        : base(activityType, time, date)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        return (_distance / GetTime()) * 60;
    }

    public override double GetPace()
    {
        return 60 / GetSpeed();
    }
}