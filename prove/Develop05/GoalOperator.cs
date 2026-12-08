using System;
using System.Collections.Generic;
using System.IO;

public class GoalOperator
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;


    // I reused this menu method from the previous assignments
    public void Start()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {_score} points.");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            Console.Write("Select a menu option: ");
            string choiceInput = Console.ReadLine();
            int option = int.Parse(choiceInput);

            if (option == 1)
            {
                CreateGoal();
            }
            else if (option == 2)
            {
                ListGoal();
            }
            else if (option == 3)
            {
                Console.Write("What is the filename you want to save? ");
                string saveFilename = Console.ReadLine();
                SaveGoals(saveFilename);
            }
            else if (option == 4)
            {
                Console.Write("Enter filename: ");
                string loadFile = Console.ReadLine();
                LoadGoals(loadFile);
            }
            else if (option == 5)
            {
                RecordGoal();
            }
            else if (option == 6)
            {
                break;
            }
        }
    }

    
    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Which type of goal would you like to create? ");
        int goalType = int.Parse(Console.ReadLine());

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());
        Goal newGoal = null;

        if (goalType == 1)
        {
            newGoal = new SimpleGoal(name, description, points);
            _goals.Add(newGoal);
        }
        else if (goalType == 2)
        {
            newGoal = new EternalGoal(name, description, points);
            _goals.Add(newGoal);
        }
        else if (goalType == 3)
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());

            newGoal = new ChecklistGoal(name, description, points, target, bonus);
            _goals.Add(newGoal);
        }
        if (newGoal != null)
        {
            Console.WriteLine($"\nGoal created! \"{newGoal.GetFunQuip()}\"");
        }
    }

    public void ListGoal()
    {
        Console.WriteLine("The goals are:");
        Console.WriteLine();

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetails()}");
        }
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.SaveGoal());
            }
        }
        Console.WriteLine("Goals saved successfully!\n");
    }

    public void LoadGoals(string filename)
    {
        _goals.Clear();

        if (File.Exists(filename))
        {
            string[] lines = File.ReadAllLines(filename);
            if (lines.Length == 0)
            {
                return;
            }

            _score = int.Parse(lines[0]);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                if (parts[0] == "SimpleGoal" && parts.Length == 5)
                {
                    string name = parts[1];
                    string description = parts[2];
                    int points = int.Parse(parts[3]);
                    bool isComplete = bool.Parse(parts[4]);

                    _goals.Add(new SimpleGoal(name, description, points, isComplete));
                }
                else if (parts[0] == "EternalGoal" && parts.Length == 4)
                {
                    string name = parts[1];
                    string description = parts[2];
                    int points = int.Parse(parts[3]);

                    _goals.Add(new EternalGoal(name, description, points));
                }
                else if (parts[0] == "ChecklistGoal" && parts.Length == 7)
                {
                    string name = parts[1];
                    string description = parts[2];
                    int points = int.Parse(parts[3]);
                    int amountCompleted = int.Parse(parts[4]);
                    int target = int.Parse(parts[5]);
                    int bonus = int.Parse(parts[6]);

                    _goals.Add(new ChecklistGoal(name, description, points, target, bonus, amountCompleted));
                }
            }

            Console.WriteLine("Goals loaded successfully!\n");
            Console.WriteLine($"Total goals loaded: {_goals.Count}");
            Console.WriteLine($"Current score: {_score}");
        }
        else
        {
            Console.WriteLine("File not found.\n");
        }
    }

    public void RecordGoal()
    {
        ListGoal();

        Console.Write("Which goal did you accomplish? ");
        int choice = int.Parse(Console.ReadLine());

        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        Goal goal = _goals[choice - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already complete.");
            return;
        }

        int pointsEarned = goal.RecordEvent();
        _score += pointsEarned;

        Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
        Console.WriteLine($"You now have {_score} points.");
    }
}