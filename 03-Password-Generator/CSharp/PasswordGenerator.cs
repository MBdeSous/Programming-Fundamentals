using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Linq;

public static class PasswordGenerator
{
    public const int MinLength = 8;
    public const int MaxLength = 128;
    public const int MaxQuantity = 20;

    public const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    public const string Digits = "0123456789";
    public const string Symbols = "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";

    public static char GetRandomCharacter(string characters)
    {
        if (string.IsNullOrEmpty(characters))
        {
            throw new ArgumentException("Character pool cannot be empty.");
        }

        int index = RandomNumberGenerator.GetInt32(characters.Length);

        return characters[index];
    }

    public static string GeneratePassword(
        int length,
        List<string> characterGroups)
    {
        if (length < MinLength || length > MaxLength)
        {
            throw new ArgumentException("Invalid password length.");
        }

        if (characterGroups == null ||
            characterGroups.Count == 0 ||
            characterGroups.Any(string.IsNullOrEmpty))
        {
            throw new ArgumentException("Character groups cannot be empty.");
        }

        if (length < characterGroups.Count)
        {
            throw new ArgumentException("Password length is too short.");
        }

        List<char> password = new List<char>();

        foreach (string group in characterGroups)
        {
            password.Add(GetRandomCharacter(group));
        }

        string characters = string.Concat(characterGroups);

        int remainingLength = length - password.Count;

        for (int i = 0; i < remainingLength; i++)
        {
            password.Add(GetRandomCharacter(characters));
        }

        SecureShuffle(password);

        return new string(password.ToArray());
    }

    private static void SecureShuffle(List<char> password)
    {
        for (int i = password.Count - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);

            char temporary = password[i];

            password[i] = password[j];
            password[j] = temporary;
        }
    }

    public static string EvaluateStrength(string password)
    {
        int score = 0;

        if (password.Length >= 12)
        {
            score++;
        }

        if (password.Length >= 16)
        {
            score++;
        }

        if (password.Any(char.IsUpper))
        {
            score++;
        }

        if (password.Any(char.IsLower))
        {
            score++;
        }

        if (password.Any(char.IsDigit))
        {
            score++;
        }

        if (password.Any(character => Symbols.Contains(character)))
        {
            score++;
        }

        if (score <= 2)
        {
            return "Weak";
        }
        else if (score <= 4)
        {
            return "Moderate";
        }
        else
        {
            return "Strong";
        }
    }
}
