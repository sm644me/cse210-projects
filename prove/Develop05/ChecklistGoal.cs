// Define a goal that should be completed a set number of times.
public class ChecklistGoal : Goal
{
    // Member variables begin with an underscore.
    private int _timesDone = 0;
    private int _timesNeeded = 0;
    private int _bonusPoints = 0;

    // Constructor method.
    public ChecklistGoal(string name, string desc, int needed, int points, int bonus) : base(name, desc, points)
    {
        _timesNeeded = needed;
        _bonusPoints = bonus;
    }
    public ChecklistGoal(string name, string desc, int points, int bonus, int needed, int done) : base(name, desc, points)
    {
        _timesDone = done;
        _timesNeeded = needed;
        _bonusPoints = bonus;
    }
    public override void DisplayAdvanced()
    {
        if (!IsComplete())
        {
            Console.Write($"- Completed {_timesDone}/{_timesNeeded}");
        }
    }
    public override int FinishTask()
    {
        _timesDone ++;
        if (IsComplete())
        {
            Console.WriteLine($"This goal is fully completed!");
            return 0;
        }
        else if (_timesDone >= _timesNeeded)
        {
            SetComplete();
            return _bonusPoints;
        }
        else
        {
            Console.WriteLine($"Progress recorded: {_timesDone}/{_timesNeeded}");
            return GetPoints();
        }
    }
    public override string Write()
    {
        return $"{GetType()}:{GetName()},{GetDesc()},{GetPoints()},{_bonusPoints},{_timesNeeded},{_timesDone}";
    }
}