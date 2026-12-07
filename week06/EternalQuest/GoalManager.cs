public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice != "6")
            {
                Console.WriteLine("Please choose an option from 1 to 6.");
            }
        }
    }

    private int GetLevel()
    {
        return _score / 1000 + 1;
    }

    private void DisplayPlayerInfo()
    {
        string[] titles = { "Novice", "Apprentice", "Adventurer", "Hero", "Champion", "Legend" };
        int level = GetLevel();
        int index = Math.Min(level - 1, titles.Length - 1);
        Console.WriteLine($"You have {_score} points. Level {level} {titles[index]}.");
    }

    private void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    private void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();
        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("That is not a valid type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();
        int points = ReadNumber("What is the amount of points associated with this goal? ");

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points, false));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ReadNumber("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadNumber("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus, 0));
        }
    }

    private void RecordEvent()
    {
        Console.WriteLine("The goals are:");
        ListGoalNames();
        int number = ReadNumber("Which goal did you accomplish? ");
        if (number < 1 || number > _goals.Count)
        {
            Console.WriteLine("That goal does not exist.");
            return;
        }

        Goal goal = _goals[number - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        int oldLevel = GetLevel();
        int earned = goal.RecordEvent();
        _score += earned;

        Console.WriteLine($"Congratulations! You have earned {earned} points!");
        if (GetLevel() > oldLevel)
        {
            Console.WriteLine($"LEVEL UP! You reached level {GetLevel()}!");
        }
    }

    private void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(fileName))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved.");
    }

    private void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string fileName = Console.ReadLine();
        if (!File.Exists(fileName))
        {
            Console.WriteLine("That file does not exist.");
            return;
        }

        string[] lines = File.ReadAllLines(fileName);
        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(":");
            string type = parts[0];
            string[] data = parts[1].Split("|");

            string name = data[0];
            string description = data[1];
            int points = int.Parse(data[2]);

            if (type == "SimpleGoal")
            {
                bool isComplete = bool.Parse(data[3]);
                _goals.Add(new SimpleGoal(name, description, points, isComplete));
            }
            else if (type == "EternalGoal")
            {
                _goals.Add(new EternalGoal(name, description, points));
            }
            else if (type == "ChecklistGoal")
            {
                int bonus = int.Parse(data[3]);
                int target = int.Parse(data[4]);
                int amountCompleted = int.Parse(data[5]);
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus, amountCompleted));
            }
        }
        Console.WriteLine("Goals loaded.");
    }

    private int ReadNumber(string prompt)
    {
        Console.Write(prompt);
        int number;
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Please enter a whole number: ");
        }
        return number;
    }
}
