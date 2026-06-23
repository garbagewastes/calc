using System.Security.Cryptography.X509Certificates;
namespace calculator
{
    internal class Program
    {
        public static ConsoleKey key;
        public static bool condition = true, menuMode = true, mainMenu = true;
        static void Main()
        {
            while (condition)
            {
                if (menuMode)
                {
                    if (mainMenu)
                    {
                        Menu.menuPrint();
                    }
                    Menu.menuControl();
                }
            }
        }

        public static void Standard()
        {

        }
    }
}
