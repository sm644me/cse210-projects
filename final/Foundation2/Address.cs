// This class is meant to hold and display data about an address.
public class Address
{
    // Member variables begin with an underscore.
    private string _street = "";
    private string _city = "";
    private string _province = "";
    private string _country = "";

    // Constructor method. Any missing details are left blank.
    public Address(string street="", string city="", string province="", string country="")
    {
        _street = street;
        _city = city;
        _province = province;
        _country = country;
    }

    // Setters to modify each piece of the address if needed.
    public void SetStreet(string street)
    {
        _street = street;
    }
    public void SetCity(string city)
    {
        _city = city;
    }
    public void SetProvince(string province)
    {
        _province = province;
    }
    public void SetCountry(string country)
    {
        _country = country;
    }

    // Return a string to display this address!
    public string GetFullAddress()
    {
        string address = _street;
        if (_city != "")
        {
            address += $", {_city}";
        }
        if (_province != "")
        {
            address += $", {_province}";
        }
        if (_country != "")
        {
            address += $", {_country}";
        }
        return address;
    }
    // Test if this is in the USA or not!
    public bool IsInUSA()
    {
        if (_country == "USA")
        {
            return true;
        }
        return false;
    }
}