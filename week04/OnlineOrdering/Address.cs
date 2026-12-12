using System;

public class Address
{
    private string _street;    
    private string _city;
    private string _stateProvince;
    private string _country;

    //Constructors
    //Constructor that ensures the proper data
    public Address(string street, string city, string stateProvince, string country)
    {
        _street = street;
        _city = city;
        _stateProvince = stateProvince;
        _country = country;
    }
    //Methods
    public bool IsUSA()
    {
        if (_country == "USAk")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public string StringFields()
    {
        return $"{_street}\n{_city}-{_stateProvince}\n{_country}";
    }
}