
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        int score = 0;
        string choice = "";

        List<Goal> goals = new List<Goal>();

        while (choice != "6")
        {
            Console.WriteLine("Welcome to Eternal Quest!");
            Console.WriteLine();
            Console.WriteLine($"You have {score} points.");
            Console.WriteLine();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("The types of Goals are:");
                    Console.WriteLine("1. Simple Goal");
                    Console.WriteLine("2. Eternal Goal");
                    Console.WriteLine("3. Checklist Goal");

                    Console.Write("Which type of goal would you like to create? ");
                    string goalType = Console.ReadLine();

                    switch (goalType)
                    {
                        case "1":
                            Console.Write("What is the name of your goal? ");
                            string shortName = Console.ReadLine();

                            Console.Write("What is a short description of it? ");
                            string description = Console.ReadLine();

                            Console.Write("What is the amount of points associated with this goal? ");
                            int points = int.Parse(Console.ReadLine());

                            SimpleGoal goal = new SimpleGoal(
                                shortName, description, points);

                            goals.Add(goal);

                            Console.WriteLine("Goal created successfully!");
                            break;

                        case "2":
                            Console.Write("What is the name of your goal? ");
                            string eternalName = Console.ReadLine();

                            Console.Write("What is a short description of it? ");
                            string eternalDescription = Console.ReadLine();

                            Console.Write("What is the amount of points associated with this goal? ");
                            int eternalPoints = int.Parse(Console.ReadLine());

                            EternalGoal eternalGoal = new EternalGoal(
                                eternalName, eternalDescription, eternalPoints);

                            goals.Add(eternalGoal);

                            Console.WriteLine("Eternal Goal created successfully!");
                            break;

                        case "3":
                            Console.Write("What is the name of your goal? ");
                            string checklistName = Console.ReadLine();

                            Console.Write("What is a short description of it? ");
                            string checklistDescription = Console.ReadLine();

                            Console.Write("What is the amount of points associated with this goal? ");
                            int checklistPoints = int.Parse(Console.ReadLine());

                            Console.Write("How many times does this goal need to be accomplished? ");
                            int target = int.Parse(Console.ReadLine());

                            Console.Write("What is the bonus for completing it? ");
                            int bonus = int.Parse(Console.ReadLine());

                            ChecklistGoal checklistGoal = new ChecklistGoal(
                                checklistName,
                                checklistDescription,
                                checklistPoints,
                                target,
                                bonus
                            );

                            goals.Add(checklistGoal);

                            Console.WriteLine("Checklist Goal created successfully!");
                            break;

                        default:
                            Console.WriteLine("Invalid goal type.");
                            break;
                    }

                    break;

                case "2":
                    Console.WriteLine("The goals are:");

                    for (int i = 0; i < goals.Count; i++)
                    {
                        Console.WriteLine(
                            $"{i + 1}. {goals[i].GetDetailsString()}");
                    }

                    break;

                case "3":
                    Console.Write("Enter the filename for the goal file: ");
                    string filename = Console.ReadLine();

                    List<string> lines = new List<string>();

                    lines.Add(score.ToString());

                    foreach (Goal goal in goals)
                    {
                        lines.Add(goal.GetStringRepresentation());
                    }

                    File.WriteAllLines(filename, lines);

                    Console.WriteLine("Goals saved successfully!");
                    break;

                case "4":
                    Console.Write("Enter the filename for the goal file: ");
                    string loadFilename = Console.ReadLine();

                    if (!File.Exists(loadFilename))
                    {
                        Console.WriteLine("File not found!");
                        break;
                    }

                    string[] savedLines = File.ReadAllLines(loadFilename);

                    if (savedLines.Length == 0)
                    {
                        Console.WriteLine("The file is empty!");
                        break;
                    }

                    if (!int.TryParse(savedLines[0], out int loadedScore))
                    {
                        Console.WriteLine("Invalid score in file!");
                        break;
                    }

                    List<Goal> loadedGoals = new List<Goal>();
                    bool validFile = true;

                    for (int i = 1; i < savedLines.Length; i++)
                    {
                        string[] parts = savedLines[i].Split('|');

                        try
                        {
                            if (parts[0] == "SimpleGoal" && parts.Length == 5)
                            {
                                SimpleGoal goal = new SimpleGoal(
                                    parts[1],
                                    parts[2],
                                    int.Parse(parts[3])
                                );

                                if (bool.Parse(parts[4]))
                                {
                                    goal.CompleteGoal();
                                }

                                loadedGoals.Add(goal);
                            }
                            else if (parts[0] == "EternalGoal" && parts.Length == 4)
                            {
                                EternalGoal goal = new EternalGoal(
                                    parts[1],
                                    parts[2],
                                    int.Parse(parts[3])
                                );

                                loadedGoals.Add(goal);
                            }
                            else if (parts[0] == "ChecklistGoal" && parts.Length == 7)
                            {
                                ChecklistGoal goal = new ChecklistGoal(
                                    parts[1],
                                    parts[2],
                                    int.Parse(parts[3]),
                                    int.Parse(parts[5]),
                                    int.Parse(parts[6]),
                                    int.Parse(parts[4])
                                );

                                loadedGoals.Add(goal);
                            }
                            else
                            {
                                validFile = false;
                                break;
                            }
                        }
                        catch (FormatException)
                        {
                            validFile = false;
                            break;
                        }
                        catch (IndexOutOfRangeException)
                        {
                            validFile = false;
                            break;
                        }
                    }

                    if (!validFile)
                    {
                        Console.WriteLine("Invalid data in goal file!");
                        break;
                    }

                    // Restore the saved score and goals only after validating the file.
                    score = loadedScore;
                    goals.Clear();
                    goals.AddRange(loadedGoals);

                    Console.WriteLine("Goals loaded successfully!");
                    break;

                case "5":
                    Console.WriteLine("Which goal did you accomplish?");

                    if (goals.Count == 0)
                    {
                        Console.WriteLine("No goals available!");
                        break;
                    }

                    for (int i = 0; i < goals.Count; i++)
                    {
                        Console.WriteLine(
                            $"{i + 1}. {goals[i].ShortName}");
                    }

                    Console.Write("Enter the number of the goal: ");

                    if (!int.TryParse(Console.ReadLine(), out int goalNumber))
                    {
                        Console.WriteLine("Please enter a valid number!");
                        break;
                    }

                    int index = goalNumber - 1;

                    if (index < 0 || index >= goals.Count)
                    {
                        Console.WriteLine("Invalid goal number!");
                        break;
                    }

                    if (goals[index].IsComplete())
                    {
                        Console.WriteLine("This goal is already complete!");
                    }
                    else
                    {
                        goals[index].RecordEvent();

                        score += goals[index].Points;

                        if (goals[index] is ChecklistGoal checklist &&
                            checklist.IsComplete())
                        {
                            score += checklist.Bonus;

                            Console.WriteLine(
                                $"Goal recorded successfully! You earned {goals[index].Points} points and a bonus of {checklist.Bonus} points!");
                        }
                        else
                        {
                            Console.WriteLine(
                                $"Goal recorded successfully! You earned {goals[index].Points} points!");
                        }
                    }

                    break;

                case "6":
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine();
        }
    }
}
