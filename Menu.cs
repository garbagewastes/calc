using Microsoft.VisualBasic.FileIO;
using System;
using System.Diagnostics.Metrics;
using static System.Console;
using static System.ConsoleKey;
using static calculator.Program;
using calculator;

public class Menu
{
    public static int option = 1;
    public static void selectText(string text)
    {
        BackgroundColor = ConsoleColor.White;
        ForegroundColor = ConsoleColor.Black;
        WriteLine($" >{text} ");
        ResetColor();
    }
    public static void menuPrint()
    {
        CursorVisible = false;
        Clear();
        WriteLine("Calculator by Quinn McCormick\n\n");
        if (option == 1) { selectText("Standard     "); }
        else { WriteLine(" Standard"); }
        if (option == 2) { selectText("Binary       "); }
        else { WriteLine(" Binary"); }
        if (option == 3) { selectText("Number Theory"); }
        else { WriteLine(" Number Theory "); }
        if (option == 4) { selectText("Matrices     "); }
        else { WriteLine(" Matrices"); }
        if (option == 5) { selectText("Exit         "); }
        else { WriteLine(" Exit"); }
    }
    public static void menuControl()
    {
        key = ReadKey(true).Key;
        if ((key == UpArrow || key == W) && option > 1) { option--; }
        else if ((key == DownArrow || key == S) && option < 5) { option++; }

        if (key == Enter)
        {
            mainMenu = false;
            switch (option)
            {
                case 1:
                    menuMode = false;
                    Standard();
                    break;
                case 2:
                    Clear();
                    WriteLine("1: Binary Addition/Subtraction\n2: Binary Conversion\n3: Binary Coded Decimal Conversion\n4: BCD addition");
                    key = ReadKey(true).Key;
                    if (key == D1)
                    {
                        menuMode = false;
                        Binary.BinaryAdditionSubtraction();
                    }
                    else if (key == D2)
                    {
                        menuMode = false;
                        Binary.ConversionMenu();
                    }
                    else if (key == D3)
                    {
                        menuMode = false;
                        Binary.BCDconversion();
                    }
                    else if (key == D4)
                    { 
                        Clear();
                        WriteLine("this is task 3");
                        ReadLine();
                        mainMenu = true;
                    }
                    else
                    {
                        mainMenu = true;
                    }
                    break;
                case 3:
                    Clear();
                    WriteLine("1: Primality\n2: Check Digits\n3: Random Number");
                    key = ReadKey(true).Key;
                    if (key == D1)
                    {
                        menuMode = false;
                        NumberTheory.Primality();
                    }
                    else if (key == D2)
                    {
                        menuMode = false;
                        NumberTheory.CheckDigits();
                    }
                    else if (key == D3)
                    {
                        menuMode = false;
                        NumberTheory.RandomNumber();
                    }
                    else
                    {
                        mainMenu = true;
                    }
                        break;
                case 4:
                    Clear();
                    WriteLine("this is task 3");
                    ReadLine();
                    mainMenu = true;
                    break;
                case 5:
                    condition = false;
                    break;
            }
        }
    }
}
