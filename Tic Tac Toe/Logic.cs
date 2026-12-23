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
        public static c


    }
}

