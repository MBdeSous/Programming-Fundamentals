import java.util.Random;
import java.util.Scanner;

public class GuessingGame {

    private static final Random random = new Random();

    public static void displayMenu() {
        System.out.println("\n================================");
        System.out.println("      NUMBER GUESSING GAME");
        System.out.println("================================");
        System.out.println("1. Easy   (1 - 50)");
        System.out.println("2. Medium (1 - 100)");
        System.out.println("3. Hard   (1 - 500)");
        System.out.println("4. Exit");
    }

    public static int selectDifficulty(Scanner scanner) {

        while (true) {

            displayMenu();

            System.out.print("Select your difficulty: ");
            String choice = scanner.nextLine().trim();

            switch (choice) {
                case "1":
                    return 50;

                case "2":
                    return 100;

                case "3":
                    return 500;

                case "4":
                    return 0;

                default:
                    System.out.println(
                        "Invalid choice. Please select 1 to 4."
                    );
            }
        }
    }

    public static int generateSecretNumber(int maxNumber) {
        return random.nextInt(maxNumber) + 1;
    }

    public static boolean validateGuess(int guess, int maxNumber) {
        return guess >= 1 && guess <= maxNumber;
    }

    public static String checkGuess(int guess, int secretNumber) {

        if (guess == secretNumber) {
            return "Correct!";
        }
        else if (guess > secretNumber) {
            return "Too high!";
        }
        else {
            return "Too low!";
        }
    }

    public static void playGame(Scanner scanner, int maxNumber) {

        int secretNumber = generateSecretNumber(maxNumber);
        int attempts = 0;

        System.out.println(
            "\nGuess a number between 1 and " + maxNumber + "."
        );

        while (true) {

            System.out.print("Enter your guess: ");

            int guess;

            try {
                guess = Integer.parseInt(
                    scanner.nextLine().trim()
                );
            }
            catch (NumberFormatException e) {
                System.out.println(
                    "Please enter a valid whole number."
                );
                continue;
            }

            if (!validateGuess(guess, maxNumber)) {
                System.out.println(
                    "Enter a number between 1 and " + maxNumber + "."
                );
                continue;
            }

            attempts++;

            String result = checkGuess(guess, secretNumber);

            System.out.println(result);

            if (guess == secretNumber) {
                System.out.println(
                    "The secret number was " + secretNumber + "."
                );
                System.out.println(
                    "Total attempts: " + attempts
                );
                break;
            }
        }
    }

    public static boolean playAgain(Scanner scanner) {

        while (true) {

            System.out.print(
                "\nWould you like to play again? (y/n): "
            );

            String choice = scanner.nextLine().trim();

            if (choice.equalsIgnoreCase("y")) {
                return true;
            }
            else if (choice.equalsIgnoreCase("n")) {
                return false;
            }
            else {
                System.out.println("Please enter y or n.");
            }
        }
    }

    public static void main(String[] args) {

        Scanner scanner = new Scanner(System.in);

        while (true) {

            int maxNumber = selectDifficulty(scanner);

            if (maxNumber == 0) {
                break;
            }

            playGame(scanner, maxNumber);

            if (!playAgain(scanner)) {
                break;
            }
        }

        System.out.println("\nThank you for playing!");

        scanner.close();
    }
}
