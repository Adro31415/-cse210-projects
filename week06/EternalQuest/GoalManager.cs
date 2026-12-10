using System;
using System.Linq;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>(){};
    private int _score = 0;

    public GoalManager()
    {

    }
    public int GetScore()
    {
        return _score;
    }
    public void Start()
    {
        string userInput = "";

        while (userInput != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("");

            Console.WriteLine("Menu Options: ");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            
            Console.Write("Select a choice from the menu: ");
            userInput = Console.ReadLine();
            Console.WriteLine("");

            if (userInput == "1")
            {
                CreateGoal();
            }
            else if (userInput == "2")
            {
                Console.WriteLine("The goals are: ");
                ListGoalDetails();
            }
            else if (userInput == "3")
            {
                SaveGoals();
            }
            else if (userInput == "4")
            {
                LoadGoals();
            }
            else if (userInput == "5")
            {
                Console.WriteLine("The goals are: ");
                ListGoalNames();

                RecordEvent();
            }
        }
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }
    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count ; i++ )
        {
            int listIndex = i + 1;
            
            Console.WriteLine($"{listIndex}. {_goals[i].GetShortName()}");
        }
        Console.WriteLine("");
    }
    public void ListGoalDetails()
    {
        int listOfGoalsIndex = 1;

        foreach (Goal a in _goals)
        {
            Console.WriteLine($"{listOfGoalsIndex}. {a.GetDetailsString()}");

            listOfGoalsIndex++;
        }   
    }
    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are: ");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2, Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");

        //asks for the type of Goals
        Console.Write("Which type of goal would you like to create? ");
        string typeOfGoal = Console.ReadLine();
        Console.WriteLine("");

        //asks for the name of the Goal
        Console.Write("What is the name of your goal? ");
        string nameOfGoal = Console.ReadLine();
        Console.WriteLine("");

        //asks for the description of the Goal
        Console.Write("What is a short description of it? ");
        string descriptionOfGoal = Console.ReadLine();
        Console.WriteLine("");

        //asks for the amount of points of the Goal    
        Console.Write("What is the amount of points associated with this goal? ");
        string pointsOfGoal = Console.ReadLine();
        Console.WriteLine("");

        if (typeOfGoal == "1")
        {
            //creates a SimpleGoal
            SimpleGoal simpleGoal = new SimpleGoal(nameOfGoal, descriptionOfGoal, pointsOfGoal);
            //adds it to _goals list
            _goals.Add(simpleGoal);
        }
        else if (typeOfGoal == "2")
        {
            //creates a EternalGoal
            EternalGoal eternalGoal = new EternalGoal(nameOfGoal, descriptionOfGoal, pointsOfGoal);
            //adds it to _goals list
            _goals.Add(eternalGoal);
        }
        //if the Goal is a ChecklistGoal
        else if (typeOfGoal == "3")
        {
            //first it asks for the remaining info needed to create a ChecklistGoal goal
            //asks for the amount of times needed to accomplish the Goal
            Console.Write("How many times does this goal needs to be accomplished for a bonus? ");
            string timesOfGoal = Console.ReadLine();
            int targetOfGoal = int.Parse(timesOfGoal);
            Console.WriteLine("");

            //asks for the amount of Bonus points 
            Console.Write("What is the bonus for accomplishing it that many times? ");
            string bonusOfGoal = Console.ReadLine();
            int bonus = int.Parse(bonusOfGoal);
            Console.WriteLine("");

            //now with the info it creates the ChecklistGoal goal
            ChecklistGoal checklistGoal = new ChecklistGoal(nameOfGoal, descriptionOfGoal, pointsOfGoal, targetOfGoal, bonus);

            //adds it to _goals list
            _goals.Add(checklistGoal);
        }
        else
        {
            Console.WriteLine("Next time type a number from 1 to 3");
        }
    }
    public void RecordEvent()
    {
        Console.Write("Which goal did you accomplished? ");
        string accomplishedGoal = Console.ReadLine();
        int numberAccomplishedGoal = int.Parse(accomplishedGoal);

        int goalsIndex = numberAccomplishedGoal - 1;

        _goals[goalsIndex].RecordEvent();

        _score += _goals[goalsIndex].GetPoints();

        Console.WriteLine($"You now have {_score} points.");

    }
    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = Console.ReadLine();
        Console.WriteLine("");
        

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine($"{_score}");

            foreach (Goal a in _goals)
            {
                outputFile.WriteLine($"{a.GetStringRepresentation()}");
            }
        }
        
    }
    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = Console.ReadLine();
        Console.WriteLine("");

        _goals.Clear();
        
        string[] lines = System.IO.File.ReadAllLines(fileName);

        string theScore = lines[0];
        _score = int.Parse(theScore);

        for (int i= 1; i < lines.Count() ; i++ )
        {
            string[] parts = lines[i].Split(":");

            if (parts[0] == "SimpleGoal")
            {
                string[] parts2 = parts[1].Split("|");

                SimpleGoal simpleGoal = new SimpleGoal(parts2[0], parts2[1], parts2[2]);
                simpleGoal.SetIsComplete(parts2[3]);

                _goals.Add(simpleGoal);
            }
            else if (parts[0] == "EternalGoal")
            {
                string[] parts2 = parts[1].Split("|");

                EternalGoal eternalGoal = new EternalGoal(parts2[0], parts2[1], parts2[2]);

                _goals.Add(eternalGoal);
            }
            else if (parts[0] == "ChecklistGoal")
            {
                string[] parts2 = parts[1].Split("|");
                int bonus = int.Parse(parts2[3]);
                int target = int.Parse(parts2[4]);

                ChecklistGoal checklistGoal = new ChecklistGoal(parts2[0], parts2[1], parts2[2], target, bonus);
                checklistGoal.SetAmountCompleted(parts2[5]);

                _goals.Add(checklistGoal);

            }

        }
    }
}