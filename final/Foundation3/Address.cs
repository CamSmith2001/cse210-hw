public class Address
{
    private string _street;
    private string _town;
    private string _state;
    private int _zipCode;

    public Address(string street, string town, string state, int zip)
    {
        _street = street;
        _town = town;
        _state = state;
        _zipCode = zip;
    }

    public string GetAddress()
    {
        return _street + ", " + _town + ", " + _state + " " + _zipCode; 
    }
}