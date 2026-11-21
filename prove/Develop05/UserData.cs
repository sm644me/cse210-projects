// Define a UserData class, which will be used to hold
// many Goal instances at once.
public class UserData
{
    // Member variables begin with an underscore.
    public List<Goal> _goals = new List<Goal>();
    public int _totalPoints = 0;

    // Constructor methods.
    public UserData()
    {
    }

    // Make a brand-new goal!
    public void CreateGoal()
    {
        Console.Write($"The types of goals are:\n  1. Simple Goal\n  2. Eternal Goal\n  3. Checklist Goal\nWhich type of goal would you like to create? ");
        int type = int.Parse(Console.ReadLine());
        Console.Write($"Name: ");
        string name = Console.ReadLine();
        Console.Write($"Description: ");
        string desc = Console.ReadLine();
        Console.Write($"Points for completion: ");
        int points = int.Parse(Console.ReadLine());
        switch (type)
        {
            case 1:
                _goals.Add(new SimpleGoal(name, desc, points));
                break;
            case 2:
                _goals.Add(new EternalGoal(name, desc, points));
                break;
            case 3:
                Console.Write($"Times needed for bonus: ");
                int needed = int.Parse(Console.ReadLine());
                Console.Write($"Points for bonus: ");
                int bonus = int.Parse(Console.ReadLine());
                _goals.Add(new ChecklistGoal(name, desc, needed, points, bonus));
                break;
            default:
                return;
        }
    }
    
    // Complete a goal!
    public void RecordEvent()
    {
        int count = 0;
        Console.WriteLine($"Enter a number to select a goal, or 0 to exit.");
        foreach (Goal g in _goals)
        {
            count ++;
            Console.WriteLine($"{count}. {g.GetName()}");
        }
        int value = int.Parse(Console.ReadLine());
        if (value == 0)
        {
            Console.WriteLine("Exiting.");
            return;
        }
        int points = _goals[value - 1].FinishTask();
        _totalPoints += points;
        Console.WriteLine($"Awarded {points} points!");
    }

    // Display relevant information.
    public void DisplayGoals()
    {
        int count = 0;
        Console.Write($"\nYou have {_totalPoints} points.");
        foreach (Goal g in _goals)
        {
            count += 1;
            Console.Write($"\n{count}. ");
            g.Display();
        }
        Console.Write($"\n");
    }

    // Save to a file.
    public void SaveToFile()
    {
        Console.WriteLine("What will you save this list of goals as? (Don't forget to add .txt!)");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            // Save every Goal. And points.
            outputFile.WriteLine(_totalPoints);
            foreach (Goal g in _goals)
            {
                outputFile.WriteLine($"{g.Write()}");
            }
        }
    }

    // Load from a file.
    public void LoadFromFile()
    {
        Console.WriteLine("What file will you load? (Don't forget to add .txt!)");
        string filename = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(filename);
        
        _goals = [];
        _totalPoints = int.Parse(lines[0]);

        // Since arrays can't be changed, a new one needs to be defined without total points.
        string[] goals = lines.Skip(1).ToArray();

        foreach (string line in goals)
        {
            string[] parts = line.Split(":");
            string[] data = parts[1].Split(",");
            if (parts[0] == "SimpleGoal")
            {
                Goal working = new SimpleGoal(data[0], data[1], int.Parse(data[2]), bool.Parse(data[3]));
                _goals.Add(working);
            }
            else if (parts[0] == "EternalGoal")
            {
                string[] date_array = data[3].Split("/");
                int[] date_int = [int.Parse(date_array[0]), int.Parse(date_array[1]), int.Parse(date_array[2])];
                DateTime date = new DateTime(date_int[2], date_int[0], date_int[1]);
                Goal working = new EternalGoal(data[0], data[1], int.Parse(data[2]), date);
                _goals.Add(working);
            }
            else if (parts[0] == "ChecklistGoal")
            {
                Goal working = new ChecklistGoal(data[0], data[1], int.Parse(data[2]), int.Parse(data[3]), int.Parse(data[4]), int.Parse(data[5]));
                _goals.Add(working);
            }
        }
    }
}