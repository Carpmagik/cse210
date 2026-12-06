using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Menu()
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

            int option = ReadInt("Select a menu option: ");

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
                Console.Write("What is the filename for the goal file? ");
                string loadFile = Console.ReadLine();
                LoadGoals(loadFile);
            }
            else if (option == 5)
            {
                RecordEvent();
            }
            else if (option == 6)
            {
                break;
            }
            else
            {
                Console.WriteLine("Please select a valid option (1-6).");
            }
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        int goalType = ReadInt("Which type of goal would you like to create? ");

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        int points = ReadInt("What is the amount of points associated with this goal? ");

        if (goalType == 1)
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (goalType == 2)
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (goalType == 3)
        {
            int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
        }
    }

    public void ListGoal()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals created yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Goal goal = _goals[i];
            string status = goal.IsComplete() ? "[X]" : "[ ]";
            Console.WriteLine($"{i + 1}. {status} {goal._name} ({goal._description}) -- {goal._points} pts");
        }
    }

    public void SaveGoals(string filename)
    {
        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                if (goal is SimpleGoal simple)
                {
                    writer.WriteLine($"SimpleGoal|{simple._name}|{simple._description}|{simple._points}|{simple.IsComplete()}");
                }
                else if (goal is EternalGoal eternal)
                {
                    writer.WriteLine($"EternalGoal|{eternal._name}|{eternal._description}|{eternal._points}");
                }
                else if (goal is ChecklistGoal checklist)
                {
                    writer.WriteLine($"ChecklistGoal|{checklist._name}|{checklist._description}|{checklist._points}|{checklist._bonus}|{checklist._target}|{checklist.GetAmountCompleted()}");
                }
            }
        }

        Console.WriteLine("Goals saved successfully!\n");
    }

    public void LoadGoals(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.\n");
            return;
        }

        _goals.Clear();
        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0)
        {
            _score = 0;
            Console.WriteLine("File was empty. Loaded 0 goals.\n");
            return;
        }

        int.TryParse(lines[0], out _score);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            string type = parts[0];

            if (type == "SimpleGoal" && parts.Length >= 5)
            {
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                bool isComplete = bool.Parse(parts[4]);

                SimpleGoal goal = new SimpleGoal(name, description, points);
                goal.SetComplete(isComplete);
                _goals.Add(goal);
            }
            else if (type == "EternalGoal" && parts.Length >= 4)
            {
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                _goals.Add(new EternalGoal(name, description, points));
            }
            else if (type == "ChecklistGoal" && parts.Length >= 7)
            {
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);
                int bonus = int.Parse(parts[4]);
                int target = int.Parse(parts[5]);
                int amountCompleted = int.Parse(parts[6]);

                ChecklistGoal goal = new ChecklistGoal(name, description, points, target, bonus);
                goal.SetAmountCompleted(amountCompleted);
                _goals.Add(goal);
            }
        }

        Console.WriteLine("Goals loaded successfully!\n");
        Console.WriteLine($"Total goals loaded: {_goals.Count}");
        Console.WriteLine($"Current score: {_score}");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record.");
            return;
        }

        ListGoal();
        int choice = ReadInt("Which goal did you accomplish? ");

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

        goal.RecordEvent();
        int earnedPoints = goal.GetPoints();
        _score += earnedPoints;
        Console.WriteLine($"Congratulations! You have earned {earnedPoints} points!");

        if (goal is ChecklistGoal checklist && checklist.IsComplete())
        {
            int bonus = checklist.GetBonus();
            _score += bonus;
            Console.WriteLine($"You earned {bonus} bonus points!");
        }

        Console.WriteLine($"You now have {_score} points.");
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a valid number.");
        }
    }
}