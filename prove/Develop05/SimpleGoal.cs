// Define a very basic goal.
public class SimpleGoal : Goal
{
    // Member variables begin with an underscore. If they exist. Which they don't.

    // Constructor method.
    public SimpleGoal(string name, string desc, int points, bool complete=false) : base(name, desc, points, complete)
    {
    }
    public override int FinishTask()
    {
        SetComplete();
        return GetPointsIfIncomplete();
    }
    public override string Write()
    {
        return $"{GetType()}:{GetName()},{GetDesc()},{GetPoints()},{IsComplete()}";
    }
}