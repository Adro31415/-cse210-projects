using System;
using System.ComponentModel;
using System.Linq;

public abstract class Goal
{
    protected string _shortName;
    protected string _description;
    protected string _points;

    public Goal(string name, string description, string points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }
    public virtual int GetPoints()
    {
        int points = int.Parse(_points);

        return points;
    }
    
    public abstract void RecordEvent();
    public abstract bool IsComplete();


    public virtual string GetDetailsString()
    {
        string check = "";

        if (IsComplete() == true)
        {
            check = "X";
        }
        else
        {
            check = "";
        }
        string details = $"[ {check} ] {_shortName} ({_description})";
        return details;
    }
    public abstract string GetStringRepresentation();


}