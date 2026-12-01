
import random


def display_menu():
    print("\n================================")
    print("      NUMBER GUESSING GAME")
    print("================================")
    print("1. Easy   (1 - 50)")
    print("2. Medium (1 - 100)")
    print("3. Hard   (1 - 500)")
    print("4. Exit")


def select_difficulty():
    while True:
        display_menu()

        choice = input("Select your difficulty: ").strip()

        if choice == "1":
            return 50

        elif choice == "2":
            return 100

        elif choice == "3":
            return 500

        elif choice == "4":
            return None

        else:
            print("Invalid choice. Please select 1 to 4.")


def generate_secret_number(max_number):
    return random.randint(1, max_number)


def validate_guess(guess, max_number):
    return 1 <= guess <= max_number


def check_guess(guess, secret_number):
    if guess == secret_number:
        return "Correct!"

    elif guess > secret_number:
        return "Too high!"

    else:
        return "Too low!"


def play_game(max_number):
    secret_number = generate_secret_number(max_number)
    attempts = 0

    print(f"\nGuess a number between 1 and {max_number}.")

    while True:

        try:
            guess = int(input("Enter your guess: "))

        except ValueError:
            print("Please enter a valid whole number.")
            continue

        if not validate_guess(guess, max_number):
            print(f"Enter a number between 1 and {max_number}.")
            continue

        attempts += 1

        result = check_guess(guess, secret_number)

        print(result)

        if guess == secret_number:
            print(f"The secret number was {secret_number}.")
            print(f"Total attempts: {attempts}")
            break


def play_again():
    while True:
        choice = input("\nWould you like to play again? (y/n): ")
        choice = choice.strip().lower()

        if choice == "y":
            return True

        elif choice == "n":
            return False

        else:
            print("Please enter y or n.")


def main():
    while True:
        max_number = select_difficulty()

        if max_number is None:
            break

        play_game(max_number)

        if not play_again():
            break

    print("\nThank you for playing!")


if __name__ == "__main__":
    main()
