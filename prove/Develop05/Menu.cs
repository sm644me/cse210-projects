// Define a Menu class, which will be used to
// display and allow users to select from options.

public class Menu
{
    // Member variables begin with an underscore.
    // Menus have lists of options and actions.
    // These lists must correspond 1-to-1.
    private List<string> _options = new List<string>();
    private List<Action> _actions = new List<Action>();

    // Constructor method.
    public Menu(List<string> options, List<Action> actions)
    {
        _options = options;
        _actions = actions;
    }

    // Pick an option and run it.
    public void DisplayAndRun()
    {
        // Display all options as a numbered list.
        int i = 0;
        Console.WriteLine("\nPlease select one of the following choices:");
        foreach (string o in _options)
        {
            i += 1;
            Console.WriteLine($"{i}. {o}");
        }

        // When getting the user's response, subtract 1 so it
        // will align with the list of actions.
        Console.Write("What would you like to do? ");
        string response = Console.ReadLine();
        int response_int = 0;
        try
        {
            response_int = int.Parse(response) - 1;
        }
        catch (System.Exception)
        {
            Console.WriteLine("Invalid input! Please input a number from the list above.");
            return;
        }
        if (-1 < response_int && response_int < _actions.Count)
            _actions[response_int]();
        else
        {
            Console.WriteLine("Invalid input! Please input a number from the list above.");
            return;
        }
    }
}