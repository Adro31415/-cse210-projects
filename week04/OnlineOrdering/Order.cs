using System;
using System.IO.Compression;

public class Order
{
    private List<Product> _products = new List<Product>();
    private Customer _customer ;

    public Order(Customer customer)
    {
        _customer = customer;
    }
    public void AddProduct(Product product)
    {
        _products.Add(product);
    }
    public float TotalCostOfOrder()
    {
        float i = 0;

        foreach (Product a in _products)
        {
            i += a.TotalCost();
        }

        if (_customer.IsUSA() == true)
        {
            i = i + 5;
        }
        else
        {
            i = i + 35;
        }

        return i;
    }
     public string PackingLabel()
    {
        string i = "";
        foreach (Product a in _products)
        {
            i = i + $"Product: {a.GetName()} - ID: {a.GetProductID()}\n"; 
        }
        return i;
    }

    public string ShippingLabel()
    {
        return $"Name: {_customer.GetName()}\nAddress: {_customer.StringShippingInfo()}";
    }



}