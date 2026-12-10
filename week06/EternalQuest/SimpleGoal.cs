using System;
using System.Linq;
public class SimpleGoal : Goal
{
    private bool _isComplete = false;

    public SimpleGoal(string name, string description, string points) : base(name, description, points)
    {}

    //to use with the Load Goals
    public void SetIsComplete(string isComplete)
    {
        bool completed = bool.Parse(isComplete);
        _isComplete = completed;
    }

    public override void RecordEvent()
    {
        Console.WriteLine($"Congratulations! You have earned {_points} points!");
        Console.WriteLine("");
        _isComplete = true;
        
        int points = int.Parse(_points);
    }
    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{_shortName}|{_description}|{_points}|{_isComplete}";
    }
}