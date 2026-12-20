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
        public static int parse(string unParsedString)
        {
            int parsedNumber = 0;
            Boolean parseResult = false;
            while (parseResult == false)
            {
                parseResult = int.TryParse(unParsedString, out parsedNumber);
                if (parseResult == false)
                {
                    UI.WriteConsole("Invalid input, Please try again");
                    unParsedString = UI.Readline();
                }

            }
            return parsedNumber;

        }
    }
}
