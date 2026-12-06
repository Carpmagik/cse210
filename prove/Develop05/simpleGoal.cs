public class SimpleGoal : Goal
{
    private bool _isComplete;

    // Constructor for creating a brand-new SimpleGoal
    public SimpleGoal(string name, string description, int points) 
        : base(name, description, points)
    {
        _isComplete = false;
    }

    // Optional second constructor for loading a saved SimpleGoal from a file
    public SimpleGoal(string name, string description, int points, bool isComplete) 
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return _points;
        }
        return 0;
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }
    public override string GetDetails()
    {
        string status = IsComplete() ? "X" : " ";
        return $"[{status}] {_name} ({_description})";
    }

    public override string SaveGoal()
    {
        return $"SimpleGoal|{_name}|{_description}|{_points}|{_isComplete}";
    }
}