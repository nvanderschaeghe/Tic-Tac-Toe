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
        public static char [,] DefaultValuesInBoard(char[,] array2D)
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
        public static char[,] PlaceCharacterOnBoard(char[,] array2D, int userInput, char playerCharacterXOrO)
        {
            int row = (userInput - 1) / 3;
            int column = (userInput - 1) % 3;
            array2D[row, column] = playerCharacterXOrO;
            return  array2D;
        }

    }
}


