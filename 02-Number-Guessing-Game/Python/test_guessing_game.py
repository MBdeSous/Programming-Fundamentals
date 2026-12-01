
import unittest

from guessing_game import (
    generate_secret_number,
    validate_guess,
    check_guess
)


class TestGuessingGame(unittest.TestCase):

    def test_correct_guess(self):
        self.assertEqual(check_guess(50, 50), "Correct!")

    def test_guess_too_high(self):
        self.assertEqual(check_guess(75, 50), "Too high!")

    def test_guess_too_low(self):
        self.assertEqual(check_guess(25, 50), "Too low!")

    def test_valid_guess(self):
        self.assertTrue(validate_guess(50, 100))

    def test_lower_boundary(self):
        self.assertTrue(validate_guess(1, 100))

    def test_upper_boundary(self):
        self.assertTrue(validate_guess(100, 100))

    def test_below_range(self):
        self.assertFalse(validate_guess(0, 100))

    def test_above_range(self):
        self.assertFalse(validate_guess(101, 100))

    def test_negative_guess(self):
        self.assertFalse(validate_guess(-10, 100))

    def test_random_number_generation(self):
        for max_number in [50, 100, 500]:
            for _ in range(100):
                number = generate_secret_number(max_number)

                self.assertGreaterEqual(number, 1)
                self.assertLessEqual(number, max_number)


if __name__ == "__main__":
    unittest.main()

