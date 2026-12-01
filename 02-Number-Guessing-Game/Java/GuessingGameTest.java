public class GuessingGameTest {

    private static int passed = 0;
    private static int failed = 0;

    public static void runTest(String testName, boolean condition) {
        if (condition) {
            System.out.println("[PASS] " + testName);
            passed++;
        } else {
            System.out.println("[FAIL] " + testName);
            failed++;
        }
    }

    public static boolean testRandomNumberGeneration() {
        int[] difficultyLevels = {50, 100, 500};

        for (int maxNumber : difficultyLevels) {
            for (int i = 0; i < 100; i++) {
                int number = GuessingGame.generateSecretNumber(maxNumber);

                if (number < 1 || number > maxNumber) {
                    return false;
                }
            }
        }

        return true;
    }

    public static void main(String[] args) {

        runTest("Correct guess",
            GuessingGame.checkGuess(50, 50).equals("Correct!"));

        runTest("Guess too high",
            GuessingGame.checkGuess(75, 50).equals("Too high!"));

        runTest("Guess too low",
            GuessingGame.checkGuess(25, 50).equals("Too low!"));

        runTest("Valid guess",
            GuessingGame.validateGuess(50, 100));

        runTest("Lower boundary",
            GuessingGame.validateGuess(1, 100));

        runTest("Upper boundary",
            GuessingGame.validateGuess(100, 100));

        runTest("Below range",
            !GuessingGame.validateGuess(0, 100));

        runTest("Above range",
            !GuessingGame.validateGuess(101, 100));

        runTest("Negative guess",
            !GuessingGame.validateGuess(-10, 100));

        runTest("Random number generation",
            testRandomNumberGeneration());

        System.out.println("\n===== TEST SUMMARY =====");
        System.out.println("Total:  " + (passed + failed));
        System.out.println("Passed: " + passed);
        System.out.println("Failed: " + failed);

        if (failed > 0) {
            System.exit(1);
        }
    }
}