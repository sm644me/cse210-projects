// This class is meant to hold a customer's info.
public class Customer
{
    // Member variables begin with an underscore.
    private string _name = "";
    private Address _address = new Address();

    // Constructor methods.
    public Customer()
    {}
    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }
    // Setters!
    public void SetName(string name)
    {
        _name = name;
    }
    public void SetAddress(Address address)
    {
        _address = address;
    }
    // Getters!
    public string GetName()
    {
        return _name;
    }
    // Getters!
    public string GetAddress()
    {
        return _address.GetFullAddress();
    }
    // Test if this is in the USA or not!
    public bool IsInUSA()
    {
        return _address.IsInUSA();
    }
}