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
            int[,] array2D = new int[ARRAY_ROWS, ARRAY_COLUMS];
            const int ROW_LOCATION_ZERO = 0;
            int rowLocation = ROW_LOCATION_ZERO;
            //Ask userinput for row en column location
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
            //Ask userinput for row en column location
            parseResult = false;
            while (parseResult == false)
            {
                UI.WriteConsole("Select the column you want to play on");
                string columnLocationRaw = UI.Readline();
                int columnLocation = Logic.Parse(columnLocationRaw);
                if (Logic.ParseResult(columnLocationRaw) == false)
                {
                    ;
                    UI.WriteConsole("Invalid input, please type another number");
                }
                if (Logic.ParseResult(columnLocationRaw) == true)
                {
                    parseResult = true;
                }

            }

        }
    }
}
