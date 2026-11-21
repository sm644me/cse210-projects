// Define a repeatable goal.
public class EternalGoal : Goal
{
    // Member variables begin with an underscore.
    private DateTime _completionTime = DateTime.MinValue;

    // Constructor method.
    public EternalGoal(string name, string desc, int points) : base(name, desc, points)
    {
    }
    public EternalGoal(string name, string desc, int points, DateTime time) : base(name, desc, points)
    {
        _completionTime = time;
        if (DateTime.Today <= _completionTime)
        {
            SetComplete();
        }
    }
    public override int FinishTask()
    {
        _completionTime = DateTime.Today;
        SetComplete();
        return GetPointsIfIncomplete();
    }
    public override string Write()
    {
        string date_and_time = _completionTime.ToString();
        string date = date_and_time.Split(" ")[0];
        return $"{GetType()}:{GetName()},{GetDesc()},{GetPoints()},{date}";
    }
}