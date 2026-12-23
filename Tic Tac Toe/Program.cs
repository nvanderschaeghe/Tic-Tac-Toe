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
            const int ROW_LOCATION_ZERO = 0;
            const int COLUMN_LOCATION_ZERO = 0;
            char[,] array2D = new char[ARRAY_ROWS, ARRAY_COLUMS];
            const char CHAR_X = 'x';
            int rowLocation = ROW_LOCATION_ZERO;
            int columnLocation = COLUMN_LOCATION_ZERO;
            UI.Intro();
            //Ask userinput for row location
            Boolean parseResult = false;
            while (parseResult == false)
            {
                UI.WriteConsole("Select the row you want to play on");
                string rowLocationRaw = UI.Readline();
                rowLocation = Logic.Parse(rowLocationRaw);
                if (Logic.ParseResult(rowLocationRaw) == false)
                {
                    UI.WriteConsole("Invalid input, please type another number");
                }
                if (Logic.ParseResult(rowLocationRaw) == true)
                {
                    parseResult = true;
                }
            }
            //Ask userinput for column location
            parseResult = false;
            while (parseResult == false)
            {
                UI.WriteConsole("Select the column you want to play on");
                string columnLocationRaw = UI.Readline();
                columnLocation = Logic.Parse(columnLocationRaw);
                if (Logic.ParseResult(columnLocationRaw) == false)
                {
                    
                    UI.WriteConsole("Invalid input, please type another number");
                }
                if (Logic.ParseResult(columnLocationRaw) == true)
                {
                    parseResult = true;
                }

            }
            //Place character in array & print array
            array2D[rowLocation, columnLocation] = CHAR_X;
            UI.PrintBoard(array2D);

        }
    }
}
