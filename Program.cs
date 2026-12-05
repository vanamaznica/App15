using System;
using System.IO;
using System.Linq;

class Program
{
    static bool IsPrime(int number)
    {
        if (number < 2)
            return false;

        for (int i = 2; i <= Math.Sqrt(number); i++)
        {
            if (number % i == 0)
                return false;
        }

        return true;
    }

    static bool IsFibonacci(int number)
    {
        if (number < 0)
            return false;

        int a = 0;
        int b = 1;

        while (a < number)
        {
            int temp = a + b;
            a = b;
            b = temp;
        }

        return a == number;
    }

    static void GenerateNumbers()
    {
        Random random = new Random();

        int primeCount = 0;
        int fibonacciCount = 0;

        using (StreamWriter primeFile = new StreamWriter("primes.txt"))
        using (StreamWriter fibonacciFile = new StreamWriter("fibonacci.txt"))
        {
            for (int i = 0; i < 100; i++)
            {
                int number = random.Next(1, 1001);

                if (IsPrime(number))
                {
                    primeFile.WriteLine(number);
                    primeCount++;
                }

                if (IsFibonacci(number))
                {
                    fibonacciFile.WriteLine(number);
                    fibonacciCount++;
                }
            }
        }

        Console.WriteLine("Generated numbers: 100");
        Console.WriteLine("Prime numbers: " + primeCount);
        Console.WriteLine("Fibonacci numbers: " + fibonacciCount);
    }

    static void ReplaceWord()
    {
        Console.WriteLine("Enter file path:");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        Console.WriteLine("Enter word to search:");
        string search = Console.ReadLine();

        Console.WriteLine("Enter replacement word:");
        string replacement = Console.ReadLine();

        if (string.IsNullOrEmpty(search))
        {
            Console.WriteLine("Search word cannot be empty!");
            return;
        }

        string text = File.ReadAllText(path);

        int count = text.Split(new string[] { search }, StringSplitOptions.None).Length - 1;

        text = text.Replace(search, replacement);

        File.WriteAllText(path, text);

        Console.WriteLine("Replacements: " + count);
        Console.WriteLine("File updated!");
    }

    static void Moderator()
    {
        Console.WriteLine("Enter text file path:");
        string textPath = Console.ReadLine();

        Console.WriteLine("Enter moderation words file path:");
        string wordsPath = Console.ReadLine();

        if (!File.Exists(textPath) || !File.Exists(wordsPath))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string text = File.ReadAllText(textPath);
        string[] words = File.ReadAllText(wordsPath)
            .Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

        int count = 0;

        foreach (string word in words)
        {
            string pattern = @"(?<!\w)" + System.Text.RegularExpressions.Regex.Escape(word) + @"(?!\w)";

            text = System.Text.RegularExpressions.Regex.Replace(
                text,
                pattern,
                match =>
                {
                    count++;
                    return new string('*', match.Value.Length);
                },
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }

        string outputPath = "moderated.txt";
        File.WriteAllText(outputPath, text);

        Console.WriteLine("Moderated words: " + count);
        Console.WriteLine("Result saved to: " + outputPath);
    }

    static void ReverseFile()
    {
        Console.WriteLine("Enter file path:");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string text = File.ReadAllText(path);

        char[] chars = text.ToCharArray();
        Array.Reverse(chars);

        string reversed = new string(chars);

        string outputPath = "reversed.txt";
        File.WriteAllText(outputPath, reversed);

        Console.WriteLine("File reversed!");
        Console.WriteLine("Result saved to: " + outputPath);
    }

    static void AnalyzeNumbers()
    {
        Console.WriteLine("Enter file path:");
        string path = Console.ReadLine();

        if (!File.Exists(path))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string[] lines = File.ReadAllLines(path);

        int positive = 0;
        int negative = 0;
        int twoDigit = 0;
        int fiveDigit = 0;

        using (StreamWriter positiveFile = new StreamWriter("positive.txt"))
        using (StreamWriter negativeFile = new StreamWriter("negative.txt"))
        using (StreamWriter twoDigitFile = new StreamWriter("two_digit.txt"))
        using (StreamWriter fiveDigitFile = new StreamWriter("five_digit.txt"))
        {
            foreach (string line in lines)
            {
                if (!int.TryParse(line, out int number))
                    continue;

                if (number > 0)
                {
                    positive++;
                    positiveFile.WriteLine(number);
                }

                if (number < 0)
                {
                    negative++;
                    negativeFile.WriteLine(number);
                }

                int digits = Math.Abs((long)number).ToString().Length;

                if (digits == 2)
                {
                    twoDigit++;
                    twoDigitFile.WriteLine(number);
                }

                if (digits == 5)
                {
                    fiveDigit++;
                    fiveDigitFile.WriteLine(number);
                }
            }
        }

        Console.WriteLine("Positive numbers: " + positive);
        Console.WriteLine("Negative numbers: " + negative);
        Console.WriteLine("Two-digit numbers: " + twoDigit);
        Console.WriteLine("Five-digit numbers: " + fiveDigit);
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nChoose task:");
            Console.WriteLine("1 - Generate numbers");
            Console.WriteLine("2 - Replace word in file");
            Console.WriteLine("3 - Moderator");
            Console.WriteLine("4 - Reverse file");
            Console.WriteLine("5 - Analyze numbers");
            Console.WriteLine("0 - Exit");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    GenerateNumbers();
                    break;

                case 2:
                    ReplaceWord();
                    break;

                case 3:
                    Moderator();
                    break;

                case 4:
                    ReverseFile();
                    break;

                case 5:
                    AnalyzeNumbers();
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Wrong choice!");
                    break;
            }
        }
    }
}