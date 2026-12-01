using System;
using System.Collections.Generic;
using Xunit;

public class PasswordGeneratorTests
{
    private readonly List<string> characterGroups = new()
    {
        PasswordGenerator.Uppercase,
        PasswordGenerator.Lowercase,
        PasswordGenerator.Digits,
        PasswordGenerator.Symbols
    };

    [Fact]
    public void PasswordHasCorrectLength()
    {
        string password = PasswordGenerator.GeneratePassword(
            16, characterGroups
        );

        Assert.Equal(16, password.Length);
    }

    [Fact]
    public void MinimumLengthIsAccepted()
    {
        string password = PasswordGenerator.GeneratePassword(
            8, characterGroups
        );

        Assert.Equal(8, password.Length);
    }

    [Fact]
    public void MaximumLengthIsAccepted()
    {
        string password = PasswordGenerator.GeneratePassword(
            128, characterGroups
        );

        Assert.Equal(128, password.Length);
    }

    [Fact]
    public void GeneratesUppercaseOnly()
    {
        string password = PasswordGenerator.GeneratePassword(
            16, new List<string> { PasswordGenerator.Uppercase }
        );

        Assert.All(password, character =>
            Assert.True(char.IsUpper(character))
        );
    }

    [Fact]
    public void GeneratesLowercaseOnly()
    {
        string password = PasswordGenerator.GeneratePassword(
            16, new List<string> { PasswordGenerator.Lowercase }
        );

        Assert.All(password, character =>
            Assert.True(char.IsLower(character))
        );
    }

    [Fact]
    public void GeneratesNumbersOnly()
    {
        string password = PasswordGenerator.GeneratePassword(
            16, new List<string> { PasswordGenerator.Digits }
        );

        Assert.All(password, character =>
            Assert.True(char.IsDigit(character))
        );
    }

    [Fact]
    public void GeneratesSymbolsOnly()
    {
        string password = PasswordGenerator.GeneratePassword(
            16, new List<string> { PasswordGenerator.Symbols }
        );

        Assert.All(password, character =>
            Assert.Contains(character, PasswordGenerator.Symbols)
        );
    }

    [Fact]
    public void ContainsAllSelectedCategories()
    {
        string password = PasswordGenerator.GeneratePassword(
            16, characterGroups
        );

        Assert.Contains(password, character => char.IsUpper(character));

        Assert.Contains(password, character => char.IsLower(character));

        Assert.Contains(password, character => char.IsDigit(character));

        Assert.Contains(password, character =>
            PasswordGenerator.Symbols.Contains(character)
        );
    }

    [Fact]
    public void ContainsOnlySelectedCharacters()
    {
        List<string> groups = new()
        {
            PasswordGenerator.Uppercase,
            PasswordGenerator.Digits
        };

        string password = PasswordGenerator.GeneratePassword(
            16, groups
        );

        string allowedCharacters = string.Concat(groups);

        Assert.All(password, character =>
            Assert.Contains(character, allowedCharacters)
        );
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(129)]
    public void RejectsInvalidPasswordLength(int length)
    {
        Assert.Throws<ArgumentException>(() =>
            PasswordGenerator.GeneratePassword(
                length, characterGroups
            )
        );
    }

    [Fact]
    public void RejectsEmptyCharacterGroups()
    {
        Assert.Throws<ArgumentException>(() =>
            PasswordGenerator.GeneratePassword(
                16, new List<string>()
            )
        );
    }

    [Fact]
    public void RejectsEmptyCharacterGroup()
    {
        Assert.Throws<ArgumentException>(() =>
            PasswordGenerator.GeneratePassword(
                16, new List<string> { "" }
            )
        );
    }

    [Fact]
    public void RejectsEmptyCharacterPool()
    {
        Assert.Throws<ArgumentException>(() =>
            PasswordGenerator.GetRandomCharacter("")
        );
    }

    [Fact]
    public void RandomCharacterBelongsToPool()
    {
        char character = PasswordGenerator.GetRandomCharacter(
            PasswordGenerator.Uppercase
        );

        Assert.Contains(character, PasswordGenerator.Uppercase);
    }

    [Theory]
    [InlineData("abcdefgh", "Weak")]
    [InlineData("Abcdef12", "Moderate")]
    [InlineData("kR7@mP2!xL9#vB4$", "Strong")]
    public void EvaluatesPasswordStrength(
        string password,
        string expectedStrength)
    {
        string actualStrength =
            PasswordGenerator.EvaluateStrength(password);

        Assert.Equal(expectedStrength, actualStrength);
    }
}
