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
            const char CHAR_O = 'o';
            Boolean endGame = false;

            UI.Intro();
            array2D = Logic.DefaultValuesInBoard(array2D);
            
            while (endGame == false)
            {
                UI.PrintBoard(array2D);
                Boolean parseResult = false;
                int userChoice = 0;
                while (parseResult == false)
                {
                    UI.WriteConsole("Player 1 - select the location you want to play on");
                    string locationRaw = UI.Readline();
                    userChoice = Logic.Parse(locationRaw);
                    if (Logic.ParseResult(locationRaw) == false)
                    {
                        UI.WriteConsole("Invalid input, please try again");
                    }
                    else
                    {
                        parseResult = true;
                    }


                }
                Logic.PlaceCharacterOnBoard(array2D, userChoice, CHAR_X);
                UI.PrintBoard(array2D);
                while (parseResult == false)
                {
                    UI.WriteConsole("Player 2 - select the location you want to play on");
                    string locationRaw = UI.Readline();
                    userChoice = Logic.Parse(locationRaw);
                    if (Logic.ParseResult(locationRaw) == false)
                    {
                        UI.WriteConsole("Invalid input, please try again");
                    }
                    else
                    {
                        parseResult = true;
                    }


                }
                Logic.PlaceCharacterOnBoard(array2D, userChoice, CHAR_O);
                UI.PrintBoard(array2D);




            }




        }
    }
}
