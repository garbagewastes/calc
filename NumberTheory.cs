using System;
using static System.Console;
using static calculator.Program;

public class NumberTheory
{
    public static void Primality()
    {
        int? num = 0, test = null;
        bool isPrime = true, repeat = true;

        do
        {
            try
            {
                Clear();
                WriteLine("Input a number to test its Primality");
                num = Convert.ToInt32(ReadLine());
            }
            catch
            {
                WriteLine("please input a valid positive whole number");
                ReadLine();
            }
        } while (num < 1);

        if (num < 2) { isPrime = false; }
        else
        {
            for (int i = 2; i < num; i++)
            {
                test = num % i;
                if (test == 0) { isPrime = false; break; }
            }
        }
        if (isPrime) { WriteLine("Is a prime number"); }
        else { WriteLine("Is not a prime number"); }

        ReadLine();
        menuMode = true;
    }

    public static void CheckDigits()
    {
        Clear();
        int checkDigit;
        int[] numbers = new int[11];
        bool validCode = false;
        WriteLine("enter an 11 digit whole number to get the check digit");
        while (!validCode)
        {
            try
            {
                string input = ReadLine();
                for (int i = 0; i < numbers.Length; i++)
                {
                    numbers[i] = Convert.ToInt32(input[i].ToString());
                    WriteLine(numbers[i]);
                }
                validCode = true;
            }
            catch
            {
                WriteLine("please enter a valid 11 digit positive whole number");
            }
        }

        checkDigit = (-1 * (3 * numbers[0] + numbers[1] + 3 * numbers[2] + numbers[3] + 3 * numbers[4] + numbers[5] +
            3 * numbers[6] + numbers[7] + 3 * numbers[8] + numbers[9] + 3 * numbers[10]) % 10) + 10;
        WriteLine($"the check digit for this code is {checkDigit}");

        ReadLine();
        menuMode = true;
    }

    public static void RandomNumber() // Linear Congruential Method X[i+1] = (a X[i] + C) % m
    {
        Clear();
        int seed = 0, a = 0, m = 0, c = 0, X = 0, p = 0;
        try
        {
            Write("seed value: ");
            seed = Convert.ToInt32(ReadLine());
            X = seed;

            Write("\nmultiplier value: ");
            a = Convert.ToInt32(ReadLine());

            Write("\nincrement value: ");
            c = Convert.ToInt32(ReadLine());

            Write("\nmod value: ");
            m = Convert.ToInt32(ReadLine());

        }
        catch
        {
            WriteLine("please input valid integers");
        }

        bool looped = false;
        do
        {
            p = X;
            Thread.Sleep(50);
            WriteLine($"\n ({a} * {X} + {c}) % {m}");
            X = (a * X + c) % m;
            WriteLine($"= {X}");
            if ((X == seed) || (X == p)) { looped = true; }
        } while (!looped);

        ReadLine();
        menuMode = true;
    }
}
