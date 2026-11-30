List<string> history = new List<string>();

while (true)
{
    Console.WriteLine("\n--- Calculator ---");
    Console.WriteLine("1. Addition");
    Console.WriteLine("2. Subtraction");
    Console.WriteLine("3. Multiplication");
    Console.WriteLine("4. Division");
    Console.WriteLine("5. View History");
    Console.WriteLine("6. Exit");

    Console.Write("Select an option: ");
    string? choice = Console.ReadLine()?.Trim();

    if (choice == "6")
    {
        Console.WriteLine("Goodbye!");
        break;
    }

    if (choice == "5")
    {
        if (history.Count == 0)
        {
            Console.WriteLine("No calculations yet.");
        }
        else
        {
            foreach (string calculation in history)
            {
                Console.WriteLine(calculation);
            }
        }

        continue;
    }

    if (choice != "1" && choice != "2" &&
        choice != "3" && choice != "4")
    {
        Console.WriteLine("Invalid option.");
        continue;
    }

    Console.Write("Enter first number: ");

    if (!double.TryParse(Console.ReadLine(), out double firstNumber))
    {
        Console.WriteLine("Invalid number.");
        continue;
    }

    Console.Write("Enter second number: ");

    if (!double.TryParse(Console.ReadLine(), out double secondNumber))
    {
        Console.WriteLine("Invalid number.");
        continue;
    }

    try
    {
        double result;
        string operation;

        switch (choice)
        {
            case "1":
                result = Calculator.Add(firstNumber, secondNumber);
                operation = "+";
                break;

            case "2":
                result = Calculator.Subtract(firstNumber, secondNumber);
                operation = "-";
                break;

            case "3":
                result = Calculator.Multiply(firstNumber, secondNumber);
                operation = "*";
                break;

            case "4":
                result = Calculator.Divide(firstNumber, secondNumber);
                operation = "/";
                break;

            default:
                continue;
        }

        string calculation =
            $"{firstNumber} {operation} {secondNumber} = {result}";

        Console.WriteLine(calculation);
        history.Add(calculation);
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Cannot divide by zero.");
    }
}