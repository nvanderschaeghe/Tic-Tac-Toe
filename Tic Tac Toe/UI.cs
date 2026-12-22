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
            string userInput = Console.ReadLine();
            return userInput;
        }

    }
}

