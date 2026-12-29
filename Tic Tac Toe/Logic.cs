using System;
using System.Collections.Generic;
using System.Text;
using Tic_Tac_Toe;


namespace Tic_Tac_Toe
{
    public class Logic
    {
        /// <summary>
        /// Attempts to convert a string into an integer using int.TryParse.
        /// </summary>
        /// <param name="rawNumber"></param>
        /// <returns>The converted integer</returns>
        public static int Parse(string unParsedString)
        {
            Boolean parseResult = int.TryParse(unParsedString, out int parsedNumber);
            return parsedNumber;
        }
        /// <summary>
        /// Attempts to convert a string into an integer using int.TryParse.
        /// </summary>
        /// <param name="rawNumber"></param>
        /// <returns>True if the string can be converted into an integer; otherwise, false.</returns>
        public static Boolean ParseResult(string unParsedString)
        {
            Boolean parseResult = int.TryParse(unParsedString, out int parsedNumber);
            return parseResult;
        }
        /// <summary>
        /// Initializes the Tic Tac Toe board by assigning a default numerical value
        /// (1-9) to each position in the 2D array.
        /// </summary>
        /// <param name="array2D"></param>
        /// <returns>The initialized 2D character array with positions numbered from 1 to 9</returns>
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
        /// Places the current player's character (X or O) on the Tic Tac Toe board
        /// based on the position selected by the user.
        /// </summary>
        /// <param name="array2D"></param>
        /// <param name="userInput"></param>
        /// <param name="playerCharacterXOrO"></param>
        /// <returns>The updated array representing the Tic Tac Toe board.</returns>
        public static char[,] PlaceCharacterOnBoard(char[,] array2D, int userInput, char playerCharacterXOrO)
        {
            int row = (userInput - 1) / 3;
            int column = (userInput - 1) % 3;
            array2D[row, column] = playerCharacterXOrO;
            return array2D;
        }
        /// <summary>
        /// Determines which character (X or O) belongs to the current player.
        /// </summary>
        /// <param name="currentPlayer"></param>
        /// <returns>The character 'x' if the current player is player 1,or 'o' if the current player is player 2.</returns>
        public static char GetPlayerCharacter(int currentPlayer)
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
        /// Switches the current player between player 1 and player 2
        /// </summary>
        /// <param name="currentPlayer"></param>
        /// <returns>The next player (2 if the current player is 1, or 1 if the current player is 2).</returns>
        public static int GetNextPlayer(int currentPlayer)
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
        /// <summary>
        /// Checks whether a player has won by having three identical characters in any horizontal row of the 2D array.
        /// </summary>
        /// <param name="array2D"></param>
        /// <returns>True if three identical characters are found horizontally; otherwise, false.</returns>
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
        /// <summary>
        /// Checks whether a player has won by having three identical characters in any vertical column of the 2D array.
        /// </summary>
        /// <param name="array2D"></param>
        /// <returns>True if three identical characters are found vertically; otherwise, false.</returns>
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
        /// <summary>
        /// Checks whether a player has won by having three identical characters in any diagonal of the 2D array.
        /// </summary>
        /// <param name="array2D"></param>
        /// <returns>True if three identical characters are found diagonally; otherwise, false.</returns>
        public static bool CheckDiagonals(char[,] array2D)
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
                if (array2D[ROW_ZERO, COLUMN_ZERO] == array2D[rowIndex, columnIndex])
                {
                    playerWon = true;
                    rowIndex++;
                    columnIndex++;
                }

                else
                {
                    playerWon = false;
                    break;
                }

            }
            return playerWon;
        }



    }
}


