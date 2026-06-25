using System;
using static System.Console;
using static System.ConsoleKey;
using static calculator.Program;

public class Binary
{
    public static void WriteBinary(string binary, bool line)
    {
        while (binary.Length % 4 !=0)
        {
            binary = "0" + binary;
        }
        for (int i = 4; i < binary.Length; i += 5)
        {
            binary = binary.Insert(i, " ");
        }
        if (line) { WriteLine(binary); }
        else { Write(binary); }
    }

    public static void WriteHex(string hex, bool line)
    {
        while(hex.Length % 2 !=0)
        {
            hex = "0" + hex;
        }
        for (int i = 2; i < hex.Length; i += 3)
        {
            hex = hex.Insert(i, " ");
        }
        if (line) { WriteLine(hex); }
        else { Write(hex); }
    }

    public static void BinaryAdditionSubtraction()
    {
        Clear();
        WriteLine("1: unsigned\n2: signed (PLEASE DON'T USE THIS TRUST ME IT WORKS JUST DON'T)");
        key = ReadKey(true).Key;
        if (key == D1) { Unsigned(); }
        else if (key == D2) { Signed(); }
        else { menuMode = true; }
    }

    public static void Unsigned()
    {
        Clear();
        int num1 = 0, num2 = 0, answer = 0;

        WriteLine("enter a binary value (no spaces): ");
        string binary1 = ReadLine();
        WriteLine("enter another binary value (no spaces): ");
        string binary2 = ReadLine();
        try
        {
            num1 = Convert.ToInt32(binary1, 2);
            num2 = Convert.ToInt32(binary2, 2);
        }
        catch
        {
            WriteLine("error invalid binary value");
        }

        WriteLine("1: +\n2: -");
        key = ReadKey(true).Key;
        if (key == D1 || key == OemPlus || key == Add)
        {
            WriteBinary(binary1, true);
            WriteLine($"({num1})");
            WriteLine("+");
            WriteBinary(binary2, true);
            WriteLine($"({num2})");
            answer = num1 + num2;
        }
        else if (key == D2 || key == OemMinus || key == Subtract)
        {
            if (num1 >= num2)
            {
                WriteBinary(binary1, true);
                WriteLine($"({num1})");
                WriteLine("-");
                WriteBinary(binary2, true);
                WriteLine($"({num2})");
            }
            answer = num1 - num2;
        }
        else { menuMode = true; }

        if (answer >= 0)
        {
            WriteLine("=");
            WriteBinary(Convert.ToString(answer, 2), true);
            Write($"({answer})");
        }
        else
        {
            WriteLine("error unsigned binary cannot be negative");
        }
        ReadLine();

        menuMode = true;
    }

    public static void Signed()
    {
        Clear();
        uint num1 = 0, num2 = 0, answer = 0;

        WriteLine("enter a binary value (no spaces): ");
        string binary1 = ReadLine();
        WriteLine("enter another binary value (no spaces): ");
        string binary2 = ReadLine();
        try
        {
            num1 = Convert.ToUInt32(binary1, 2);
            num2 = Convert.ToUInt32(binary2, 2);
        }
        catch
        {
            WriteLine("error invalid binary value");
        }

        WriteLine("1: +\n2: -");
        key = ReadKey(true).Key;
        if (key == D1 || key == OemPlus || key == Add)
        {
            WriteBinary(binary1, true);
            WriteLine($"({num1})");
            WriteLine("+");
            WriteBinary(binary2, true);
            WriteLine($"({num2})");
            answer = num1 + num2;
        }
        else if (key == D2 || key == OemMinus || key == Subtract)
        {
            WriteBinary(binary1, true);
            WriteLine($"({num1})");
            WriteLine("-");
            WriteBinary(binary2, true);
            WriteLine($"({num2})");
            answer = num1 - num2;
        }
        else { menuMode = true; }

            WriteLine("=");
        WriteBinary(Convert.ToString(answer, 2), true);
        Write($"({answer})");
        ReadLine();

        menuMode = true;
    }

    public static void ConversionMenu()
    {
        Clear();
        WriteLine("1: Conversion from Decimal\n2: Conversion from binary\n3: Conversion from Hexadecimal");
        key = ReadKey(true).Key;
        if (key == D1) { ConversionFromInt(); }
        else if (key == D2) { ConversionFromBinary(); }
        else if (key == D3) { ConversionFromHex(); }
        else { menuMode = true; }
    }

    public static void ConversionFromInt()
    {
        Clear();
        int num = 0;
        string binary = "", hex = "";

        Write("enter an integer value: ");
        try
        {
            num = Convert.ToInt32(ReadLine());
            WriteBinary(Convert.ToString(num, 2), true);
            WriteHex(Convert.ToString(num, 16), true);
        }
        catch
        {
            Write("error invalid integer");
        }
        ReadLine();

        menuMode = true;
    }

    public static void ConversionFromBinary()
    {
        Clear();
        int num = 0;

        WriteLine("enter a binary value (no spaces): ");
        string binary = ReadLine();
        try
        {
            num = Convert.ToInt32(binary, 2);
            WriteLine(Convert.ToInt32(binary, 2));
            WriteHex(Convert.ToString(num, 16), true);
        }
        catch
        {
            WriteLine("error invalid binary number");
        }
        ReadLine();

        menuMode = true;
    }

    public static void ConversionFromHex()
    {
        Clear();
        int num = 0;

        Write("enter a hexadecimal value: ");
        string hex = ReadLine();
        try
        {
            num = Convert.ToInt32(hex, 16);
            WriteLine(Convert.ToInt32(hex, 16));
            WriteBinary(Convert.ToString(num, 2), true);
        }
        catch
        {
            WriteLine("error invalid hexadecimal number");
        }
        ReadLine();

        menuMode = true;
    }

    public static void BCDconversion()
    {
        Clear();
        string numString = "";
        int temp;

        Write("enter an integer value: ");
        numString = ReadLine();
        try
        {
            string[] binary = new string[numString.Length];
            for (int i = 0; i < numString.Length; i++)
            {
                temp = Convert.ToInt32(Convert.ToString(numString[i]));
                binary[i] = Convert.ToString(temp, 2);
                WriteBinary(binary[i], false);
                Write(" ");
            }
        }
        catch
        {
            WriteLine("error invalid integer");
        }
        ReadLine();

        menuMode = true;
    }

}
