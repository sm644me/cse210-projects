// This class is meant to hold and display data about a product in an order.
public class Product
{
    // Member variables begin with an underscore.
    private string _name = "";
    private int _id = 0;
    private int _unitPrice = 0;
    private int _unitCount = 0;

    // Constructor method.
    public Product(string name, int id, int unitPrice, int unitCount)
    {
        _name = name;
        _id = id;
        _unitPrice = unitPrice;
        _unitCount = unitCount;
    }
    // Setters!
    public void SetName(string name)
    {
        _name = name;
    }
    public void SetID(int id)
    {
        _id = id;
    }
    public void SetPrice(int price)
    {
        _unitPrice = price;
    }
    public void SetCount(int count)
    {
        _unitCount = count;
    }

    // Getters!
    public string GetName()
    {
        return _name;
    }
    public string GetIDString()
    {
        return $"ID {_id}";
    }
    public int GetTotalCost()
    {
        return _unitPrice * _unitCount;
    }
}