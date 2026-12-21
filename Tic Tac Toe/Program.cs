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
            //Ask userinput for row en column location
            UI.WriteConsole("Select the column you want to play on");
            string rowLocationRaw = UI.Readline();
            int rowLocation = Logic.Parse(rowLocationRaw);

            UI.WriteConsole("Select the column you want to play on");
            string columnLocationRaw = UI.Readline();
            int columnLocation = Logic.Parse(columnLocationRaw);

        }
    }
}
