// Define a Goal class, which tracks
// general info for all goals.
// This should not be instantiated alone!

public abstract class Goal
{
    // Member variables begin with an underscore.
    private string _name = "";
    private string _desc = "";
    private int _points = 0;
    private bool _isComplete = false;

    // Constructor methods.
    public Goal()
    {
    }
    public Goal(string name, string desc, int points)
    {
        _name = name;
        _desc = desc;
        _points = points;
    }
    public Goal(string name, string desc, int points, bool complete)
    {
        _name = name;
        _desc = desc;
        _points = points;
        _isComplete = complete;
    }

    // Regular methods.
    public void Display()
    {
        string completion_mark = "[ ]";
        if (IsComplete())
        {
            completion_mark = "[X]";
        }
        Console.Write($"{completion_mark} {_name} ({_desc}) ");
        DisplayAdvanced();
    }
    public virtual void DisplayAdvanced()
    {
    }
    public abstract string Write();
    public abstract int FinishTask();
    public void SetComplete()
    {
        _isComplete = true;
    }
    public virtual int GetPointsIfIncomplete()
    {
        if (IsComplete())
        {
            Console.WriteLine($"This goal is already complete!");
            return 0;
        }
        else
        {
            return _points;
        }
    }
    public string GetName()
    {
        return _name;
    }
    public string GetDesc()
    {
        return _desc;
    }
    public int GetPoints()
    {
        return _points;
    }
    public bool IsComplete()
    {
        return _isComplete;
    }
}