using System;

namespace CommandCenter_Part1
{
    class Program
    {
        static void Main(string[] args)
        {
            string userName = "Guest";
            bool isOperational = true;
            int commandsProcessed = 0;

            Console.WriteLine("Welcome to the Command Center!");

            while (isOperational)
            {
                Console.Write("\nEnter command: ");
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";

                commandsProcessed++;

                switch (input)
                {
                    case "help":
                        ShowHelp();
                        break;

                    case "set_name":
                        userName = SetUserName();
                        break;

                    case "status":
                        ShowStatus(userName, isOperational, commandsProcessed);
                        break;

                    case "exit":
                        Console.WriteLine("Goodbye!");
                        isOperational = false;
                        break;

                    default:
                        Console.WriteLine("Invalid command. Type 'help' for options.");
                        break;
                }
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine("\nAvailable Commands:");
            Console.WriteLine(" help - Show available commands");
            Console.WriteLine(" set_name - Change the username");
            Console.WriteLine(" status - Show current system status");
            Console.WriteLine(" exit - Exit the program");
        }

        static string SetUserName()
        {
            Console.Write("Enter new username: ");
            string name = Console.ReadLine() ?? "Guest";
            Console.WriteLine($"Username updated to {name}");
            return name;
        }

        static void ShowStatus(string userName, bool isOperational, int commandsProcessed)
        {
            Console.WriteLine($"\nUser: {userName}");
            Console.WriteLine($"Operational: {isOperational}");
            Console.WriteLine($"Commands processed: {commandsProcessed}");
        }
    }
}
