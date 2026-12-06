using System;

class Program
{
    static void Main(string[] args)
    {
        Address a1 = new Address("555 Elm Street", "San Francisco", "California", "USA");
        Customer c1 = new Customer("Johnny Basic", a1);
        Order o1 = new Order(c1);
        o1.AddProduct("Bread", 537, 799, 2);
        o1.AddProduct("Eggs", 124, 1599, 1);
        o1.AddProduct("Milk", 7680, 499, 1);

        int cost = o1.CalculateTotalCost();
        int costPennies = cost % 100;
        int costDollars = (cost - costPennies) / 100;
        string labelPacking = o1.GetPackingLabel();
        string labelShipping = o1.GetShippingLabel();
        Console.WriteLine($"ORDER 1\nTotal cost: ${costDollars}.{costPennies.ToString().PadLeft(2, '0')}\nPacking:\n{labelPacking}Ship to:\n{labelShipping}\n");

        Address a2 = new Address("777 Busy Avenue", "Townplace", "A County", "Not the USA");
        Customer c2 = new Customer("Sarah Advanced", a2);
        Order o2 = new Order(c2);
        o2.AddProduct("Rocks", 925, 399, 2);
        o2.AddProduct("Doorhinge", 22, 2599, 7);
        o2.AddProduct("Fallen Leaves", 137, 199, 3);

        cost = o2.CalculateTotalCost();
        costPennies = cost % 100;
        costDollars = (cost - costPennies) / 100;
        labelPacking = o2.GetPackingLabel();
        labelShipping = o2.GetShippingLabel();
        Console.WriteLine($"ORDER 2\nTotal cost: ${costDollars}.{costPennies.ToString().PadLeft(2, '0')}\nPacking:\n{labelPacking}Ship to:\n{labelShipping}\n");
    }
}