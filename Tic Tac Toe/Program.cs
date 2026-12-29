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
            const int player1 = 1;
            Boolean endGame = false;
            int currentplayer = player1;

            UI.Intro();
            array2D = Logic.DefaultValuesInBoard(array2D);
            
            while (endGame == false)
            {
                char characterToPlaceInBoard = Logic.GetPlayerCharacter(currentplayer);
                UI.PrintBoard(array2D);
                Boolean parseResult = false;
                int userChoice = 0;
                while (parseResult == false)
                {
                    UI.WriteConsole($"Player {currentplayer} - select the location you want to play on");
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
                Logic.PlaceCharacterOnBoard(array2D, userChoice, characterToPlaceInBoard);
                UI.PrintBoard(array2D);
                if(Logic.CheckHorizontals(array2D) == true || Logic.CheckVerticals(array2D) == true || Logic.CheckDiagonals(array2D) == true )
                {
                    UI.WriteConsole($"Player {currentplayer} won the game");
                    endGame = true;
                }

                currentplayer = Logic.GetNextPlayer(currentplayer);


            }

        }
    }
}
