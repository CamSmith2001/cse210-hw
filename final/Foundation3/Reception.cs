public class Reception : Event
{
    private bool _rsvp;

    public Reception(string title, string description, string date, string time, Address address, string eventType, bool rsvp) 
        : base(title, description, date, time, address, eventType)
    {
        _rsvp = rsvp;
    }

    public bool GetRSVP()
    {
        return _rsvp;
    }

    public override string GetFullDetails()
    {
        string standardDetails = GetStandardDetails();
        
        return $"{standardDetails} Email for RSVP: AreYouComing?@Yahoo.com";
    }
}