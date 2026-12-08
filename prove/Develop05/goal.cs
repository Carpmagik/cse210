using System;
using System.Collections.Generic;

//Extra effort was adding motivational quotes everytime you create a goal..
public abstract class Goal
{
    protected string _name;
    protected string _description;
    protected int _points;
    protected string _funQuip;

    private static Random _random = new Random();

    private static List<string> _quotes = new List<string>
    {
        "Future you is already cheering you on!",
        "Practice makes perfect",
        "One check at a time",
        "Keep going!",
        "You got this"
    };

    public Goal(string name, string description, int points)
        : this(name, description, points, GetRandomQuote())
    {
    }

    public Goal(string name, string description, int points, string funQuip)
    {
        _name = name;
        _description = description;
        _points = points;
        _funQuip = funQuip;
    }

    protected static string GetRandomQuote()
    {
        return _quotes[_random.Next(_quotes.Count)];
    }

    public string GetFunQuip()
    {
        return _funQuip;
    }

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetDetails();
    public abstract string SaveGoal();
};