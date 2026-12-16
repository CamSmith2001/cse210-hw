public class Gathering : Event
{
    private string _weatherForcast;

    public Gathering(string title, string description, string date, string time, Address address, string eventType, string weatherForcast) 
        : base(title, description, date, time, address, eventType)
    {
        _weatherForcast = weatherForcast;
    }

    public string GetWeatherForcast()
    {
        return _weatherForcast;
    }

    public override string GetFullDetails()
    {
        string standardDetails = GetStandardDetails();
        
        return $"{standardDetails} Weather Forcast: It's going to be {_weatherForcast}";
    }


}