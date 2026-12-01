# Password Generator

A command-line password generator implemented in Python and C#. The application generates random passwords using cryptographically secure random number generation and allows users to customise their password requirements.

## Project Objectives

- Practise fundamental programming concepts in multiple languages.
- Understand cryptographically secure random number generation.
- Implement input validation and exception handling.
- Develop reusable and maintainable functions.
- Apply automated unit testing.
- Understand basic password security principles.

## Features

- Configurable password length between 8 and 128 characters.
- Optional uppercase letters, lowercase letters, numbers and special characters.
- Guaranteed inclusion of every selected character category.
- Cryptographically secure random character selection.
- Secure password shuffling.
- Basic password strength estimation.
- Generate up to 20 passwords at once.
- Input validation and exception handling.
- Repeat password generation without restarting the application.

## Technologies Used

| Python | C# |
|---|---|
| Python 3 | .NET 9 |
| secrets | RandomNumberGenerator |
| string | System.Collections.Generic |
| random.SystemRandom | System.Security.Cryptography |
| unittest | xUnit |

## Project Structure

```text
03-Password-Generator/
├── Python/
│   ├── password_generator.py
│   └── test_password_generator.py
├── CSharp/
│   ├── CSharp.csproj
│   ├── PasswordGenerator.cs
│   └── Program.cs
├── CSharp.Tests/
│   ├── CSharp.Tests.csproj
│   └── UnitTest1.cs
└── README.md
```

## Running the Application

Run the following commands from the project directory.

### Python

```bash
python Python/password_generator.py
```

### C#

```bash
dotnet run --project CSharp/CSharp.csproj
```

## Automated Testing

Both implementations include automated tests covering password generation, character selection, boundary values, invalid arguments and password strength classification.

The Python implementation also includes tests for interactive input validation.

### Python Tests

```bash
python -m unittest discover -s Python -v
```

### C# Tests

```bash
dotnet test CSharp.Tests/CSharp.Tests.csproj
```

### Test Results

| Implementation | Passed | Failed |
|---|---:|---:|
| Python | 23 | 0 |
| C# | 20 | 0 |
| Total | 43 | 0 |

## Security Considerations

The application uses cryptographically secure random number generators instead of conventional pseudo-random number generators.

Every selected character category is represented in the generated password, and the characters are securely shuffled to avoid predictable positions.

The password strength classification is a simplified educational heuristic and should not be considered a comprehensive security assessment. Password length, randomness and uniqueness remain important security considerations.

## Concepts Practised

- Functions and methods
- Conditional statements
- Loops
- Lists and collections
- Exception handling
- Input validation
- Cryptographically secure randomness
- Fisher–Yates shuffling
- Separation of concerns
- Defensive programming
- Unit testing
- Parameterized testing
- Mocking user input

## Future Improvements

- Configurable exclusion of ambiguous characters.
- Improved password strength estimation.
- Passphrase generation.
- Graphical user interface.
- Additional integration tests.

## Author

[Marco Brazao de Sousa](https://github.com/MBdeSous)