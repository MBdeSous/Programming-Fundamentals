def add(first_number, second_number):
    return first_number + second_number

def subtract(first_number, second_number):
    return first_number - second_number

def multiply(first_number, second_number):
    return first_number * second_number

def divide(first_number, second_number):
    return first_number / second_number

def display_menu():
    print("\n--- Calculator ---")
    print("1. Addition")
    print("2. Subtraction")
    print("3. Multiplication")
    print("4. Division")
    print("5. View History")
    print("6. Exit")

def main():
    history = []

    while True:
        display_menu()

        choice = input("Select an option: ").strip()

        if choice == "6":
            print("Goodbye!")
            break

        if choice == "5":
            if not history:
                print("No calculations yet.")
            else:
                for calculation in history:
                    print(calculation)

            continue

        if choice not in ("1", "2", "3", "4"):
            print("Invalid option.")
            continue

        try:
            first_number = float(input("Enter first number: "))
            second_number = float(input("Enter second number: "))

            if choice == "1":
                result = add(first_number, second_number)
                operator = "+"

            elif choice == "2":
                result = subtract(first_number, second_number)
                operator = "-"

            elif choice == "3":
                result = multiply(first_number, second_number)
                operator = "*"

            else:
                result = divide(first_number, second_number)
                operator = "/"

            calculation = (
                f"{first_number:g} {operator} "
                f"{second_number:g} = {result:g}"
            )

            print(calculation)
            history.append(calculation)

        except ValueError:
            print("Please enter valid numbers.")

        except ZeroDivisionError:
            print("Cannot divide by zero.")


if __name__ == "__main__":
    main()