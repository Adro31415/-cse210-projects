using System;

public class Customer
{
    private string _customerName;
    private Address _address;

    public Customer(string name, Address address)
    {
        _customerName = name;
        _address = address;
    }

    public string GetName()
    {
        return _customerName;
    }
    public string StringShippingInfo()
    {
        return _address.StringFields();
    }

    public bool IsUSA()
    {
        if (_address.IsUSA() == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}