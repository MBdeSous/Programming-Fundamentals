import secrets
import string
import random


MIN_LENGTH = 8
MAX_LENGTH = 128
MAX_QUANTITY = 20


def display_menu():
    print("\n" + "=" * 45)
    print("          SECURE PASSWORD GENERATOR")
    print("=" * 45)


def ask_yes_no(question):
    while True:
        answer = input(question).strip().lower()

        if answer == "y":
            return True

        elif answer == "n":
            return False

        else:
            print("Please enter y or n.")


def get_valid_integer(question, minimum, maximum):
    while True:
        try:
            value = int(input(question))

            if value < minimum or value > maximum:
                print(
                    f"Please enter a number between "
                    f"{minimum} and {maximum}."
                )
                continue

            return value

        except ValueError:
            print("Please enter a valid whole number.")


def select_character_groups():
    while True:
        character_groups = []

        if ask_yes_no("Include uppercase letters? (y/n): "):
            character_groups.append(string.ascii_uppercase)

        if ask_yes_no("Include lowercase letters? (y/n): "):
            character_groups.append(string.ascii_lowercase)

        if ask_yes_no("Include numbers? (y/n): "):
            character_groups.append(string.digits)

        if ask_yes_no("Include special characters? (y/n): "):
            character_groups.append(string.punctuation)

        if not character_groups:
            print("You must select at least one character category.")
            continue

        return character_groups


def generate_password(length, character_groups):
    if length < MIN_LENGTH or length > MAX_LENGTH:
        raise ValueError("Invalid password length.")

    if not character_groups or any(not group for group in character_groups):
        raise ValueError("Character groups cannot be empty.")

    if length < len(character_groups):
        raise ValueError("Password length is too short.")

    password = []

    for group in character_groups:
        password.append(secrets.choice(group))

    characters = "".join(character_groups)

    remaining_length = length - len(password)

    for _ in range(remaining_length):
        password.append(secrets.choice(characters))

    random.SystemRandom().shuffle(password)

    return "".join(password)


def evaluate_strength(password):
    score = 0

    if len(password) >= 12:
        score += 1

    if len(password) >= 16:
        score += 1

    if any(char.isupper() for char in password):
        score += 1

    if any(char.islower() for char in password):
        score += 1

    if any(char.isdigit() for char in password):
        score += 1

    if any(char in string.punctuation for char in password):
        score += 1

    if score <= 2:
        return "Weak"

    elif score <= 4:
        return "Moderate"

    else:
        return "Strong"


def main():
    while True:
        display_menu()

        length = get_valid_integer(
            "Enter password length (8-128): ",
            MIN_LENGTH,
            MAX_LENGTH
        )

        character_groups = select_character_groups()

        quantity = get_valid_integer(
            "How many passwords would you like (1-20): ",
            1,
            MAX_QUANTITY
        )

        print("\nGenerated passwords:")
        print("-" * 45)

        for i in range(quantity):
            password = generate_password(length, character_groups)
            strength = evaluate_strength(password)

            print(f"{i + 1}. {password} | Strength: {strength}")

        print("-" * 45)

        if not ask_yes_no("\nGenerate more passwords? (y/n): "):
            print("Thank you for using the Password Generator!")
            break


if __name__ == "__main__":
    main()
