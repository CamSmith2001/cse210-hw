public class Bike : Activity
{
    private double _speed;

    public Bike(string activityType, int time, string date, double speed)
        : base(activityType, time, date)
    {
        _speed = speed;
    }

    public override double GetDistance()
    {
        return (_speed * GetTime()) / 60;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetPace()
    {
        return 60 / _speed;
    }
}