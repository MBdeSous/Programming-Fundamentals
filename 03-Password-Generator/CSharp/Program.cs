using System;
using System.Collections.Generic;

public class Program
{
    public static void DisplayMenu()
    {
        Console.WriteLine("\n" + new string('=', 45));
        Console.WriteLine("          SECURE PASSWORD GENERATOR");
        Console.WriteLine(new string('=', 45));
    }

    public static bool AskYesNo(string question)
    {
        while (true)
        {
            Console.Write(question);

            string? input = Console.ReadLine();

            if (input == null)
            {
                throw new OperationCanceledException();
            }

            string answer = input.Trim().ToLowerInvariant();

            if (answer == "y")
            {
                return true;
            }
            else if (answer == "n")
            {
                return false;
            }
            else
            {
                Console.WriteLine("Please enter y or n.");
            }
        }
    }

    public static int GetValidInteger(
        string question,
        int minimum,
        int maximum)
    {
        while (true)
        {
            Console.Write(question);

            string? input = Console.ReadLine();

            if (input == null)
            {
                throw new OperationCanceledException();
            }

            if (!int.TryParse(input, out int value))
            {
                Console.WriteLine("Please enter a valid whole number.");
                continue;
            }

            if (value < minimum || value > maximum)
            {
                Console.WriteLine(
                    $"Please enter a number between {minimum} and {maximum}."
                );

                continue;
            }

            return value;
        }
    }

    public static List<string> SelectCharacterGroups()
    {
        while (true)
        {
            List<string> characterGroups = new List<string>();

            if (AskYesNo("Include uppercase letters? (y/n): "))
            {
                characterGroups.Add(PasswordGenerator.Uppercase);
            }

            if (AskYesNo("Include lowercase letters? (y/n): "))
            {
                characterGroups.Add(PasswordGenerator.Lowercase);
            }

            if (AskYesNo("Include numbers? (y/n): "))
            {
                characterGroups.Add(PasswordGenerator.Digits);
            }

            if (AskYesNo("Include special characters? (y/n): "))
            {
                characterGroups.Add(PasswordGenerator.Symbols);
            }

            if (characterGroups.Count == 0)
            {
                Console.WriteLine(
                    "You must select at least one character category."
                );

                continue;
            }

            return characterGroups;
        }
    }

    public static void Main(string[] args)
    {
        try
        {
            while (true)
            {
                DisplayMenu();

                int length = GetValidInteger(
                    "Enter password length (8-128): ",
                    PasswordGenerator.MinLength,
                    PasswordGenerator.MaxLength
                );

                List<string> characterGroups = SelectCharacterGroups();

                int quantity = GetValidInteger(
                    "How many passwords would you like (1-20): ",
                    1,
                    PasswordGenerator.MaxQuantity
                );

                Console.WriteLine("\nGenerated passwords:");
                Console.WriteLine(new string('-', 45));

                for (int i = 0; i < quantity; i++)
                {
                    string password = PasswordGenerator.GeneratePassword(
                        length,
                        characterGroups
                    );

                    string strength = PasswordGenerator.EvaluateStrength(
                        password
                    );

                    Console.WriteLine(
                        $"{i + 1}. {password} | Strength: {strength}"
                    );
                }

                Console.WriteLine(new string('-', 45));

                if (!AskYesNo("\nGenerate more passwords? (y/n): "))
                {
                    Console.WriteLine(
                        "Thank you for using the Password Generator!"
                    );

                    break;
                }
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("\nApplication closed.");
        }
    }
}
