using System;

class Program
{
    static void Main()
    {
        while (true)
        {
              
            Console.WriteLine(" unified program ");
            Console.WriteLine("1. expression calculator (+ and -)");
            Console.WriteLine("2. caesar cipher");
            Console.WriteLine("3. forbidden words filter");
            Console.WriteLine("0. exit");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Calculator();
                    break;
                case "2":
                    CaesarCipher();
                    break;
                case "3":
                    WordFilter();
                    break;
                case "0":
                    Console.WriteLine("goodbye!");
                    return;
                default:
                    Console.WriteLine("invalid choice!");
                    break;
            }

            Console.WriteLine("\npress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    //1
    static void Calculator()
    {
        Console.WriteLine("\n=== expression calculator ===");
        Console.Write("enter arithmetic expression (only + and -): ");
        string expression = Console.ReadLine();

        double result = CalculateExpression(expression);
        Console.WriteLine($"result: {result}");
    }

    static double CalculateExpression(string expression)
    {
        //remove spaces from expression
        expression = expression.Replace(" ", "");

        //count how many numbers we have
        int numberCount = CountNumbers(expression);
        double[] numbers = new double[numberCount];
        char[] operators = new char[numberCount - 1];

        //parse expression into numbers and operators
        string currentNumber = "";
        int numIndex = 0;
        int opIndex = 0;

        for (int i = 0; i < expression.Length; i++)
        {
            char c = expression[i];

            if (char.IsDigit(c) || c == '.')
            {
                //build current number
                currentNumber += c;
            }
            else if (c == '+' || c == '-')
            {
                //save number and operator
                if (currentNumber != "")
                {
                    numbers[numIndex++] = double.Parse(currentNumber);
                    currentNumber = "";
                }
                operators[opIndex++] = c;
            }

            if (i == expression.Length - 1 && currentNumber != "")
            {
                numbers[numIndex] = double.Parse(currentNumber);
            }
        }

        //calculate result starting from first number
        double result = numbers[0];
        for (int i = 0; i < operators.Length; i++)
        {
            if (operators[i] == '+')
                result += numbers[i + 1];
            else if (operators[i] == '-')
                result -= numbers[i + 1];
        }

        return result;
    }

    //helper method to count numbers in expression
    static int CountNumbers(string expression)
    {
        int count = 1;

        for (int i = 0; i < expression.Length; i++)
        {
            if (expression[i] == '+' || expression[i] == '-')
            {
                count++;
            }
        }

        return count;
    }

    //2: 
    static void CaesarCipher()
    {
        Console.WriteLine("\ncaesar cipher ");
        Console.Write("enter text to encrypt: ");
        string text = Console.ReadLine();

        Console.Write("enter shift key: ");
        int shift = int.Parse(Console.ReadLine());

        string encrypted = CaesarCipherEncrypt(text, shift);
        Console.WriteLine($"encrypted text: {encrypted}");

        //demonstrate decryption
        string decrypted = CaesarCipherEncrypt(encrypted, -shift);
        Console.WriteLine($"decrypted text: {decrypted}");
    }

    static string CaesarCipherEncrypt(string text, int shift)
    {
        char[] result = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (char.IsLetter(c))
            {
                //determine base character (A for uppercase, a for lowercase)
                char baseChar = char.IsUpper(c) ? 'A' : 'a';
                // calculate new position with shift
                int newPos = (c - baseChar + shift) % 26;
                //handle negative positions
                if (newPos < 0) newPos += 26;
                //convert back to character
                result[i] = (char)(newPos + baseChar);
            }
            else
            {
                //keep non-letter characters as they are
                result[i] = c;
            }
        }

        return new string(result);
    }

    //3:
    static void WordFilter()
    {
        Console.WriteLine("forbidden words filter ");

        //default text for demonstration
        string defaultText = @"To be, or not to be, that is the question,
Whether 'tis nobler in the mind to suffer
The slings and arrows of outrageous fortune,
Or to take arms against a sea of troubles,
And by opposing end them? To die: to sleep;
No more; and by a sleep to say we end
The heart-ache and the thousand natural shocks
That flesh is heir to, 'tis a consummation
Devoutly to be wish'd. To die, to sleep";

        Console.WriteLine("use default text? (y/n): ");
        string useDefault = Console.ReadLine();

        string text;
        if (useDefault.ToLower() == "y")
        {
            text = defaultText;
            Console.WriteLine("\ndefault text:");
            Console.WriteLine(text);
        }
        else
        {
            Console.WriteLine("enter your text:");
            text = Console.ReadLine();
        }

        Console.Write("\nenter forbidden words separated by space: ");
        string input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("no words entered for filtering!");
            return;
        }

        //split input into separate words
        string[] words = input.Split(' ');
        int totalWords = words.Length;
        int[] statistics = new int[totalWords]; //arr for replacement counts

        string filteredText = FilterMultipleWords(text, words, statistics);

        Console.WriteLine("\nfiltered text:");
        Console.WriteLine(filteredText);

        //display statistics
        Console.WriteLine("\nstatistics:");
        bool hasReplacements = false;
        for (int i = 0; i < totalWords; i++)
        {
            if (statistics[i] > 0)
            {
                Console.WriteLine($"  {words[i]}: {statistics[i]} replacement(s)");
                hasReplacements = true;
            }
        }

        if (!hasReplacements)
        {
            Console.WriteLine("  no replacements made");
        }
    }

    static string FilterMultipleWords(string text, string[] forbiddenWords, int[] statistics)
    {
        char[] result = text.ToCharArray();

        //process each forbidden word
        for (int wordIndex = 0; wordIndex < forbiddenWords.Length; wordIndex++)
        {
            string word = forbiddenWords[wordIndex];
            if (string.IsNullOrEmpty(word)) continue;

            string lowerWord = word.ToLower(); //for caseinsensitive comparison
            int i = 0;

            //search through entire text
            while (i <= text.Length - word.Length)
            {
                //check if current position matches the word
                bool match = true;
                for (int j = 0; j < word.Length; j++)
                {
                    if (char.ToLower(text[i + j]) != lowerWord[j])
                    {
                        match = false;
                        break;
                    }
                }

                //if match found and it's a whole word, replace with asterisks
                if (match && IsWordBoundary(text, i, word.Length))
                {
                    for (int j = 0; j < word.Length; j++)
                    {
                        result[i + j] = '*';
                    }
                    statistics[wordIndex]++; 
                    i += word.Length; 
                }
                else
                {
                    i++; //move to next character
                }
            }
        }

        return new string(result);
    }

    //check if word at given position has proper boundaries
    static bool IsWordBoundary(string text, int start, int length)
    {
        //check left boundary (start of text or non-letter before)
        bool leftBoundary = start == 0 || !char.IsLetter(text[start - 1]);
        //check right boundary (end of text or non-letter after)
        bool rightBoundary = start + length >= text.Length || !char.IsLetter(text[start + length]);

        return leftBoundary && rightBoundary;
    }
}