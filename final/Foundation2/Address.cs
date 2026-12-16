public class Address
{
    private string _street;
    private string _city;
    private string _state;
    private string _province;
    private string _country;
    private bool _inUSA;

    public Address(string street, string city, string state, string province, string country)
    {
        _street = street;
        _city = city;
        _state = state;
        _province = province;
        _country = country;
        _inUSA = true;
    }

    public bool IsInUSA()
    {
        if (_country != "USA")
        {
            return _inUSA = false;    
        }

        else
        {
            return _inUSA = true;
        }
        
    }

    public string GetFullAddress()
    {
        if (_inUSA)
        {
            return _street + ", " + _city + ", " + _state + " " + _country;
        }

        else
        {
            return _street + ", " + _city + ", " + _province + " " + _country;
        }
        
    }
}