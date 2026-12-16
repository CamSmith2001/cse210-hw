public class Event
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private string _eventType;
    private Address _address;
    
    public Event(string title, string description, string date, string time, Address address, string eventType)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _eventType = eventType;
        _address = address;
    }

    public string GetStandardDetails()
    {
        return _title + "\n" + _description + "\n" + _date + "\n" + _time + "\n" + _address.GetAddress();
    }

    public virtual string GetFullDetails()
    {
        string standardDetails = GetStandardDetails();
        
        return standardDetails;
    }

    public string GetShortDescription()
    {
        return $"Type: {_eventType} Title: {_title} Date: {_date}";
    }
}