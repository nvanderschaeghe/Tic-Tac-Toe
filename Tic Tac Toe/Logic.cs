using System;
using System.Collections.Generic;
using System.Text;
using Tic_Tac_Toe;


namespace Tic_Tac_Toe
{
    public class Logic
    {
        /// <summary>
        /// Try Parse string to integer
        /// </summary>
        /// <param name="rawNumber"></param>
        /// <returns>number converted to integer</returns>
        public static int Parse(string unParsedString)
        {
            Boolean parseResult = int.TryParse(unParsedString, out int parsedNumber);
            return parsedNumber;
        }
        public static Boolean ParseResult(string unParsedString)
        {
            Boolean parseResult = int.TryParse(unParsedString, out int parsedNumber);
            return parseResult;
        }
        /// <summary>
        /// Places default values in board
        /// </summary>
        /// <param name="array2D"></param>
        /// <returns>Default board</returns>
        public static char[,] DefaultValuesInBoard(char[,] array2D)
        {
            array2D[0, 0] = '1';
            array2D[0, 1] = '2';
            array2D[0, 2] = '3';
            array2D[1, 0] = '4';
            array2D[1, 1] = '5';
            array2D[1, 2] = '6';
            array2D[2, 0] = '7';
            array2D[2, 1] = '8';
            array2D[2, 2] = '9';
            return array2D;

        }
        /// <summary>
        /// Places character in multidimensional Array
        /// </summary>
        /// <param name="array2D"></param>
        /// <param name="userInput"></param>
        /// <param name="playerCharacterXOrO"></param>
        /// <returns>Updated multidimensional Array</returns>
        public static char[,] PlaceCharacterOnBoard(char[,] array2D, int userInput, char playerCharacterXOrO)
        {
            int row = (userInput - 1) / 3;
            int column = (userInput - 1) % 3;
            array2D[row, column] = playerCharacterXOrO;
            return array2D;
        }
        /// <summary>
        /// Determins the Character to place on board
        /// </summary>
        /// <param name="currentPlayer"></param>
        /// <returns>CHAR to place on board, X or O</returns>
        public static char DetermineCharacter(int currentPlayer)
        {
            const char CHARACTER_NOT_DETERMINED = '0';
            char returnCharacter = CHARACTER_NOT_DETERMINED;
            const char CHAR_X = 'x';
            const char CHAR_O = 'o';
            const int player1 = 1;
            const int player2 = 2;
            if (currentPlayer == player1)
            {
                returnCharacter = CHAR_X;

            }
            if (currentPlayer == player2)
            {
                returnCharacter = CHAR_O;
            }
            return returnCharacter;

        }
        /// <summary>
        /// changes the players' roles
        /// </summary>
        /// <param name="currentPlayer"></param>
        /// <returns>new player</returns>
        public static int SwitchPlayers(int currentPlayer)
        {
            const int NEW_PLAYER_NOT_DETERMINED = 0;
            int newPlayer = NEW_PLAYER_NOT_DETERMINED;
            const int player1 = 1;
            const int player2 = 2;
            if (currentPlayer == player1)
            {
                newPlayer = player2;
            }
            if (currentPlayer == player2)
            {
                newPlayer = player1;
            }
            return newPlayer;
        }
        public static bool CheckHorizontals(char[,] array2D)
        {

            const int ROW_ZERO = 0;
            const int COLUMN_ZERO = 0;
            const int ARRAY_ROWS = 3;
            const int ARRAY_COLUMN = 3;
            int rowIndex = ROW_ZERO;
            int columnIndex = COLUMN_ZERO;
            Boolean playerWon = false;
            while (rowIndex < ARRAY_ROWS)
            {
                if (array2D[rowIndex, COLUMN_ZERO] == array2D[rowIndex, columnIndex])
                {
                    playerWon = true;
                    columnIndex++;
                    if (columnIndex == ARRAY_COLUMN)
                    {
                        if (playerWon == true)
                        {
                            break;
                        }
                        else
                        {
                            rowIndex++;
                            columnIndex = COLUMN_ZERO;
                        }

                    }

                }
                else
                {
                    playerWon = false;
                    rowIndex++;
                    columnIndex = COLUMN_ZERO;
                }

            }
            return playerWon;
        }
        public static bool CheckVerticals(char[,] array2D)
        {

            const int ROW_ZERO = 0;
            const int COLUMN_ZERO = 0;
            const int ARRAY_ROWS = 3;
            const int ARRAY_COLUMN = 3;
            int rowIndex = ROW_ZERO;
            int columnIndex = COLUMN_ZERO;
            Boolean playerWon = false;
            while (columnIndex < ARRAY_COLUMN)
            {
                if (array2D[ROW_ZERO, columnIndex] == array2D[rowIndex, columnIndex])
                {
                    playerWon = true;
                    rowIndex++;
                    if (rowIndex == ARRAY_ROWS)
                    {
                        if (playerWon == true)
                        {
                            break;
                        }
                        else
                        {
                            columnIndex++;
                            rowIndex = ROW_ZERO;
                        }

                    }

                }
                else
                {
                    playerWon = false;
                    columnIndex++;
                    rowIndex = ROW_ZERO;
                }

            }
            return playerWon;
        }



    }
}


