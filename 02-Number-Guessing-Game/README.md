# Number Guessing Game

A command-line number guessing game implemented in Python and Java.
The player attempts to guess a randomly generated number within a
selected difficulty range while receiving feedback after each guess.

This project forms part of the Programming Fundamentals repository
and focuses on developing programming logic, problem-solving skills,
input validation, exception handling, and automated testing.

## Features

- Random number generation
- Three difficulty levels
- High and low feedback after each guess
- Attempt tracking
- Input validation
- Exception handling
- Replay functionality
- Exit functionality
- Modular code structure
- Automated testing

## Difficulty Levels

| Difficulty | Number Range |
|------------|--------------|
| Easy       | 1 - 50       |
| Medium     | 1 - 100      |
| Hard       | 1 - 500      |

## Technologies Used

| Technology | Purpose |
|------------|---------|
| Python | Python implementation |
| Java | Java implementation |
| unittest | Python automated testing |
| Java custom test runner | Java automated testing |
| Git | Version control |
| GitHub | Source code hosting |
| Visual Studio Code | Development environment |

## Project Structure

```text
02-Number-Guessing-Game/
├── Python/
│   ├── guessing_game.py
│   └── test_guessing_game.py
├── Java/
│   ├── GuessingGame.java
│   └── GuessingGameTest.java
└── README.md
```

## How the Game Works

1. The player selects a difficulty level.
2. The application generates a random number within the selected range.
3. The player enters a guess.
4. The application validates the input.
5. Feedback is provided if the guess is too high or too low.
6. The process repeats until the correct number is guessed.
7. The total number of valid attempts is displayed.
8. The player can choose to play again or exit.

Invalid inputs do not count towards the total number of attempts.

## Getting Started

### Prerequisites

- Python 3
- Java Development Kit (JDK 21 recommended)
- Git (optional, for cloning the repository)

No external libraries or dependencies are required.

### Clone the Repository

```bash
git clone https://github.com/MBdeSous/Programming-Fundamentals.git
cd Programming-Fundamentals/02-Number-Guessing-Game
```

### Running the Python Version

From the project directory:

```bash
python Python/guessing_game.py
```

### Running the Java Version

From the project directory:

```bash
cd Java
javac GuessingGame.java
java GuessingGame
```

## Example Output

```text
================================
      NUMBER GUESSING GAME
================================
1. Easy   (1 - 50)
2. Medium (1 - 100)
3. Hard   (1 - 500)
4. Exit

Select your difficulty: 1

Guess a number between 1 and 50.

Enter your guess: 25
Too high!

Enter your guess: 10
Too low!

Enter your guess: 17
Correct!
The secret number was 17.
Total attempts: 3

Would you like to play again? (y/n): n

Thank you for playing!
```

## Testing

Both implementations include automated tests covering the core
game logic and input validation.

### Test Coverage

| Test Case | Python | Java |
|-----------|--------|------|
| Correct guess | Yes | Yes |
| Guess too high | Yes | Yes |
| Guess too low | Yes | Yes |
| Valid guess | Yes | Yes |
| Lower boundary | Yes | Yes |
| Upper boundary | Yes | Yes |
| Below allowed range | Yes | Yes |
| Above allowed range | Yes | Yes |
| Negative guess | Yes | Yes |
| Random number generation | Yes | Yes |

A total of 20 automated test cases are included across both
implementations.

### Running Python Tests

From the project directory:

```bash
python -m unittest discover -s Python -v
```

### Running Java Tests

From the project directory:

```bash
cd Java
javac GuessingGame.java GuessingGameTest.java
java GuessingGameTest
```

### Manual Testing

Manual testing is used to verify interactive functionality, including:

- Difficulty selection
- Invalid menu options
- Non-numeric input
- Attempt tracking
- Replay functionality
- Application termination

## Programming Concepts

This project demonstrates the following programming concepts:

- Variables and data types
- Conditional statements
- Boolean expressions
- Loops and control flow
- Functions and methods
- Random number generation
- Input validation
- Exception handling
- Modular programming
- Automated testing
- Boundary value testing

## Learning Outcomes

Developing the same application in Python and Java provides an
opportunity to understand how programming concepts can be applied
across different languages.

The project highlights differences in syntax, static and dynamic
typing, compilation, exception handling, method declarations,
and testing approaches while maintaining consistent application logic.

## Potential Improvements

- Limited attempts based on difficulty
- Player scoring system
- Personal best tracking
- Game statistics
- Graphical user interface
- Multiplayer functionality
- Additional unit and integration tests

## Author

[Marco Brazao de Sousa](https://github.com/MBdeSous)

Part of the Programming Fundamentals project series.