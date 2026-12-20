using System;
using System.Collections.Generic;
using System.Text;

namespace Tic_Tac_Toe
{
    public static class UI
    {
        /// <summary>
        /// Write any string to console
        /// </summary>
        /// <param name="input1"></param>
        public static void WriteConsole(string input1)
        {
            Console.WriteLine(input1);
        }
        /// <summary>
        /// Get user input in string format
        /// </summary>
        /// <returns>user input in string format</returns>
        public static string Readline()
        {
            string result = Console.ReadLine();
            return result;
        }
        /// <summary>
        /// Ask user input and parse to integer
        /// </summary>
        /// <returns>returns integer value</returns>
        public static int GetUserIntegerInput(string input1)
        {
            Console.WriteLine($"{input1}");
            string userInputRaw = Console.ReadLine();
            int userInputParsed = Logic.parse(userInputRaw);
            return userInputParsed;
        }

    }
}

