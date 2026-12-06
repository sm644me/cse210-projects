// This class is meant to comprise a customer's order for products.
public class Order
{
    // Member variables begin with an underscore.
    private List<Product> _products = new List<Product>();
    private Customer _customer = new Customer();

    // Constructor methods.
    public Order()
    {}
    public Order(Customer customer)
    {
        _customer = customer;
    }
    public void SetCustomer(Customer customer)
    {
        _customer = customer;
    }
    public void AddProduct(string name, int id, int unitPrice, int unitCount)
    {
        Product p = new Product(name, id, unitPrice, unitCount);
        _products.Add(p);
    }
    // Add everything up, then display it properly.
    // Costs should be counted in pennies.
    public int CalculateTotalCost()
    {
        int costShipping = 35;
        if (_customer.IsInUSA())
        {
            costShipping = 5;
        }
        
        int cost = 0;
        foreach (Product p in _products)
        {
            cost += p.GetTotalCost();
        }
        cost += costShipping;
        
        return cost;
    }
    
    // Make a proper label.
    public string GetPackingLabel()
    {
        string label = "";
        string name = "";
        string id = "";
        string part = "";
        foreach (Product p in _products)
        {
            name = p.GetName();
            id = p.GetIDString();
            part = $"{name} - {id}\n";
            label += part;
        }
        return label;
    }
    public string GetShippingLabel()
    {
        string label = $"{_customer.GetName()}\n{_customer.GetAddress()}";
        return label;
    }
}