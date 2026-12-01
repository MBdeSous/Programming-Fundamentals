
import unittest
import string

from unittest.mock import patch

from password_generator import (
    generate_password,
    evaluate_strength,
    ask_yes_no,
    get_valid_integer,
    select_character_groups
)


class TestPasswordGenerator(unittest.TestCase):

    def setUp(self):
        self.character_groups = [
            string.ascii_uppercase,
            string.ascii_lowercase,
            string.digits,
            string.punctuation
        ]

    def test_password_length(self):
        password = generate_password(16, self.character_groups)
        self.assertEqual(len(password), 16)

    def test_minimum_length(self):
        password = generate_password(8, self.character_groups)
        self.assertEqual(len(password), 8)

    def test_maximum_length(self):
        password = generate_password(128, self.character_groups)
        self.assertEqual(len(password), 128)

    def test_uppercase_only(self):
        password = generate_password(16, [string.ascii_uppercase])
        self.assertTrue(all(char.isupper() for char in password))

    def test_lowercase_only(self):
        password = generate_password(16, [string.ascii_lowercase])
        self.assertTrue(all(char.islower() for char in password))

    def test_numbers_only(self):
        password = generate_password(16, [string.digits])
        self.assertTrue(all(char.isdigit() for char in password))

    def test_symbols_only(self):
        password = generate_password(16, [string.punctuation])
        self.assertTrue(
            all(char in string.punctuation for char in password)
        )

    def test_all_character_categories(self):
        password = generate_password(16, self.character_groups)

        self.assertTrue(any(char.isupper() for char in password))
        self.assertTrue(any(char.islower() for char in password))
        self.assertTrue(any(char.isdigit() for char in password))
        self.assertTrue(
            any(char in string.punctuation for char in password)
        )

    def test_selected_characters_only(self):
        groups = [string.ascii_uppercase, string.digits]
        password = generate_password(16, groups)

        allowed_characters = "".join(groups)

        self.assertTrue(
            all(char in allowed_characters for char in password)
        )

    def test_invalid_short_length(self):
        with self.assertRaises(ValueError):
            generate_password(7, self.character_groups)

    def test_invalid_long_length(self):
        with self.assertRaises(ValueError):
            generate_password(129, self.character_groups)

    def test_empty_character_groups(self):
        with self.assertRaises(ValueError):
            generate_password(16, [])

    def test_empty_character_group(self):
        with self.assertRaises(ValueError):
            generate_password(16, [""])

    def test_weak_password(self):
        self.assertEqual(
            evaluate_strength("abcdefgh"),
            "Weak"
        )

    def test_moderate_password(self):
        self.assertEqual(
            evaluate_strength("Abcdef12"),
            "Moderate"
        )

    def test_strong_password(self):
        self.assertEqual(
            evaluate_strength("kR7@mP2!xL9#vB4$"),
            "Strong"
        )

    @patch("builtins.input", return_value="y")
    def test_yes_response(self, mock_input):
        self.assertTrue(ask_yes_no("Continue? "))

    @patch("builtins.input", return_value="n")
    def test_no_response(self, mock_input):
        self.assertFalse(ask_yes_no("Continue? "))

    @patch("builtins.input", side_effect=["invalid", "Y"])
    def test_invalid_yes_no_response(self, mock_input):
        self.assertTrue(ask_yes_no("Continue? "))

    @patch("builtins.input", return_value="16")
    def test_valid_integer(self, mock_input):
        self.assertEqual(
            get_valid_integer("Enter length: ", 8, 128),
            16
        )

    @patch(
        "builtins.input",
        side_effect=["hello", "7", "129", "16"]
    )
    def test_invalid_integer_responses(self, mock_input):
        self.assertEqual(
            get_valid_integer("Enter length: ", 8, 128),
            16
        )

    @patch(
        "builtins.input",
        side_effect=["y", "n", "y", "n"]
    )
    def test_character_group_selection(self, mock_input):
        self.assertEqual(
            select_character_groups(),
            [string.ascii_uppercase, string.digits]
        )

    @patch(
        "builtins.input",
        side_effect=["n", "n", "n", "n", "y", "n", "n", "n"]
    )
    def test_no_character_categories_selected(self, mock_input):
        self.assertEqual(
            select_character_groups(),
            [string.ascii_uppercase]
        )


if __name__ == "__main__":
    unittest.main()
