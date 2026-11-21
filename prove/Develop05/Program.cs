using System;

// CREATIVITY BONUS - Eternal goals can only be completed once per day.
// This includes saving the date when it's completed, writing it to a file, and loading that date from a file to refresh the goal.

class Program
{
    static void ExitProgram()
    {
        // Simply exit the entire program.
        // I'm sure there's a better way to break the loop later...
        // But I don't know what it is yet.
        System.Environment.Exit(1);
    }
    static void Main(string[] args)
    {       
        // Define the main menu and all of its choices and actions.
        UserData activeData = new UserData();
        List<string> menuOptions = ["Create new goal", "Display all goals", "Save to file", "Load from file", "Record Event", "Quit"];
        List<Action> menuActions = [activeData.CreateGoal, activeData.DisplayGoals, activeData.SaveToFile, activeData.LoadFromFile, activeData.RecordEvent, ExitProgram];
        Menu mainMenu = new Menu(menuOptions, menuActions);

        // Initialization.
        bool isActive = true;
        Console.WriteLine("Welcome to the goal tracking program!");

        // Begin the main program loop!
        // This is only a single statement.
        // All functionality is handled with methods.
        while (isActive)
        {
            mainMenu.DisplayAndRun();
        }
    }
}