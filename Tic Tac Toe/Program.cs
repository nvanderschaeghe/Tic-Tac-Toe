using System.ComponentModel;
using System.Data.Common;

namespace Tic_Tac_Toe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int ARRAY_ROWS = 3;
            const int ARRAY_COLUMS = 3;
            char[,] array2D = new char[ARRAY_ROWS, ARRAY_COLUMS];
            const char CHAR_X = 'x';

            UI.Intro();
            //Ask userinput for location
            Boolean parseResult = false;
            while (parseResult == false)
            {
                UI.WriteConsole("Select the location you want to play on");
                string locationRaw = UI.Readline();
                int location = Logic.Parse(locationRaw);
                if (Logic.ParseResult(locationRaw) == false)
                {
                    UI.WriteConsole("Invalid input, please try again");

                }
                else
                {
                    parseResult = true;
                }

            }


            ////Place character in array & print array
            //array2D[rowLocation, columnLocation] = CHAR_X;
            //UI.PrintBoard(array2D);

        }
    }
}
