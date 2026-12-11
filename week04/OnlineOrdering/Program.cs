using System;

class Program
{
    static void Main(string[] args)
    {
        //info customer 1
        Address address1 = new Address("742 Evergreen Terrace", "Springfield", "OR", "USA");
        Customer customer1 = new Customer("Elder Smith", address1);
        Product product01 = new Product("Wireless Ergonomic Mouse", "WM-104", 25.50f, 2);
        Product product02 = new Product("Mechanical Keyboard", "MK-209", 85.00f, 1);
        Product product03 = new Product("USB-C Braided Cable", "UC-312", 12.00f, 3);
        //info customer 2
        Address address2 = new Address("1840 Rue Sainte-Catherine", "Montreal", "QC", "Canada");
        Customer customer2 = new Customer("Hermana Ferreira", address2);
        Product product11 = new Product("Noise-Canceling Headphones", "NC-401", 120.00f, 1);
        Product product12 = new Product("Aluminum Laptop Stand", "LS-515", 35.00f, 2);
        Product product13 = new Product("Webcam Privacy Cover", "WC-608", 8.50f, 2);

        Order order1 = new Order(customer1);
        Order order2 = new Order(customer2);

        order1.AddProduct(product01);
        order1.AddProduct(product02);
        order1.AddProduct(product03);

        order2.AddProduct(product11);
        order2.AddProduct(product12);
        order2.AddProduct(product13);

        //display of Order 1
        Console.WriteLine("");
        Console.WriteLine("Packing Label --");
        Console.WriteLine(order1.PackingLabel());
        Console.WriteLine("Shipping Label --");
        Console.WriteLine(order1.ShippingLabel());
        Console.WriteLine("");
        Console.WriteLine("Total price of the order --");
        Console.WriteLine(order1.TotalCostOfOrder());
        //display of order 2
        Console.WriteLine("");
        Console.WriteLine("Packing Label --");
        Console.WriteLine(order2.PackingLabel());
        Console.WriteLine("Shipping Label --");
        Console.WriteLine(order2.ShippingLabel());
        Console.WriteLine("");
        Console.WriteLine("Total price of the order --");
        Console.WriteLine(order2.TotalCostOfOrder());
    }
}