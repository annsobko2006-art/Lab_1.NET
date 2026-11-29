class Program
{
    private const int MinNumber = 1;
    private const int MaxNumber = 1000;
    private const int MaxAttempts = 10;

    static void Main()
    {
        List<int> attemptsHistory = new();
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Гра «Вгадай число» ===");
            Console.WriteLine("1. Вихід");
            Console.WriteLine("2. Нова гра");
            Console.WriteLine("3. Показати статистику за сеанс");

            int choice = ReadInt("Ваш вибір: ", 1, 3);

            isRunning = choice switch
            {
                1 => false,
                2 => HandleNewGame(attemptsHistory),
                3 => HandleShowStatistics(attemptsHistory),
                _ => true
            };
        }

        Console.WriteLine("Дякуємо за гру! Роботу завершено.");
    }

    static bool HandleNewGame(List<int> attemptsHistory)
    {
        Console.WriteLine($"\nЯ загадав число від {MinNumber} до {MaxNumber}. У вас є {MaxAttempts} спроб!");

        int usedAttempts = PlayRound(MaxAttempts);
        attemptsHistory.Add(usedAttempts);

        return true;
    }

    static bool HandleShowStatistics(List<int> attemptsHistory)
    {
        Console.WriteLine("\n=== Статистика за сеанс ===");

        if (attemptsHistory.Count == 0)
        {
            Console.WriteLine("Статистика порожня — ви ще не зіграли жодної партії.");
            return true;
        }

        int bestAttempts = FindBestAttempts(attemptsHistory);
        double averageAttempts = CalculateAverageAttempts(attemptsHistory);

        Console.WriteLine($"Зіграно партій: {attemptsHistory.Count}");
        Console.WriteLine($"Найкращий результат: {bestAttempts} спроб(и)");
        Console.WriteLine($"Середня кількість спроб: {averageAttempts:F2}");

        return true;
    }

    // Повертає кількість використаних спроб (1..maxAttempts)
    static int PlayRound(int maxAttempts)
    {
        Random rnd = new();
        int secretNumber = rnd.Next(MinNumber, MaxNumber + 1);

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            int guess = ReadInt($"Спроба {attempt}/{maxAttempts} — введіть число ({MinNumber}..{MaxNumber}): ", MinNumber, MaxNumber);

            if (guess == secretNumber)
            {
                Console.WriteLine(attempt == 1
                    ? $"Неймовірно! Ви вгадали з 1-ї спроби! Загадане число: {secretNumber}."
                    : $"Вітаю! Ви вгадали число {secretNumber} за {attempt} спроб(и).");
                return attempt;
            }

            int remaining = maxAttempts - attempt;

            if (remaining > 0)
            {
                string hint = guess < secretNumber ? "більше" : "менше";
                Console.WriteLine($"Загадане число {hint}. Залишилось спроб: {remaining}.");
            }
            else
            {
                Console.WriteLine($"Спроби вичерпано! Загадане число було: {secretNumber}.");
            }
        }

        return maxAttempts;
    }

    static int FindBestAttempts(List<int> results)
    {
        int best = results[0];

        foreach (int r in results)
        {
            if (r < best)
            {
                best = r;
            }
        }

        return best;
    }

    static double CalculateAverageAttempts(List<int> results)
    {
        if (results.Count == 0)
        {
            return 0;
        }

        int sum = 0;

        foreach (int r in results)
        {
            sum += r;
        }

        return (double)sum / results.Count;
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}