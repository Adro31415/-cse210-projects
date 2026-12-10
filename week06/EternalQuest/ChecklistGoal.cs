using System;
using System.Drawing;
using System.Linq;
public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name,string description,string points, int target, int bonus) : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
    }

    //to use with the Load Goals
    public void SetAmountCompleted(string amountCompleted)
    {
        int completed = int.Parse(amountCompleted);
        _amountCompleted = completed;
    }

    public override int GetPoints()
    {
        if (_amountCompleted == _target)
        {
            return base.GetPoints() + _bonus;
        }
        else
        {
            return base.GetPoints();
        }
    }

    public override void RecordEvent()
    {
        _amountCompleted += 1;

        if (_amountCompleted != _target)
        {
            Console.WriteLine($"Congratulations! You have earned {_points} points!");
            
            int points = int.Parse(_points);
        }
        else if (_amountCompleted == _target)
        {
            int pointsWithBonus = GetPoints();

            Console.WriteLine($"Congratulations! You have earned {pointsWithBonus} points!");
            Console.WriteLine("");
        }
    }

    public override bool IsComplete()
    {
        if (_amountCompleted >= _target)
        {
            return true;
        }
        else return false;
    }
    public override string GetDetailsString()
    {
        string check = "";

        if (_amountCompleted == _target)
        {
            check = "X";
        }
        else
        {
            check = "";
        }
        string details = $"[ {check} ] {_shortName} ({_description}) -- Currently completed: {_amountCompleted}/{_target}";
        return details;
    }
    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{_shortName}|{_description}|{_points}|{_bonus}|{_target}|{_amountCompleted}";
    }
}