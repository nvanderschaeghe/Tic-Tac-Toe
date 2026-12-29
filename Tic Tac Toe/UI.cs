using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Tic_Tac_Toe
{
    public static class UI
    {
        /// <summary>
        /// Writes the provided string to the console.
        /// </summary>
        /// <param name="input1"></param>
        public static void WriteConsole(string input1)
        {
            Console.WriteLine(input1);
        }
        /// <summary>
        /// Reads a line of user input from the console.
        /// </summary>
        /// <returns>The string entered by the user.</returns>
        public static string Readline()
        {
            string userInput = Console.ReadLine();
            return userInput;
        }
        /// <summary>
        /// Clears the console and displays the current state of the Tic Tac Toe board.
        /// </summary>
        /// <param name="arrayInput"></param>
        public static void PrintBoard(char[,] arrayInput)
        {
            Console.Clear();

            Console.WriteLine($" {arrayInput[0, 0]} | {arrayInput[0, 1]} | {arrayInput[0, 2]} ");
            Console.WriteLine("---+---+---");
            Console.WriteLine($" {arrayInput[1, 0]} | {arrayInput[1, 1]} | {arrayInput[1, 2]} ");
            Console.WriteLine("---+---+---");
            Console.WriteLine($" {arrayInput[2, 0]} | {arrayInput[2, 1]} | {arrayInput[2, 2]} ");
        }
        /// <summary>
        /// Displays the Tic Tac Toe introduction
        /// a brief explanation of the game rules and instructions for the players.
        /// Waits for user input before proceeding and clears the console between screens.
        /// </summary>
        public static void Intro()
        {
            Console.WriteLine("######## ####  ######     ########    ###     ######     ########  #######  ########");
            Console.WriteLine("   ##     ##  ##    ##       ##      ## ##   ##    ##       ##    ##     ## ##      "); 
            Console.WriteLine("   ##     ##  ##             ##     ##   ##  ##             ##    ##     ## ##      "); 
            Console.WriteLine("   ##     ##  ##             ##    ##     ## ##             ##    ##     ## ######  "); 
            Console.WriteLine("   ##     ##  ##             ##    ######### ##             ##    ##     ## ##      "); 
            Console.WriteLine("   ##     ##  ##    ##       ##    ##     ## ##    ##       ##    ##     ## ##      "); 
            Console.WriteLine("   ##    ####  ######        ##    ##     ##  ######        ##     #######  ########");
            Console.WriteLine("Welcome to my TIC TAC TOE game, Press any key to continue");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("TIC TAC TOE is played on a three by three grid by two players, who alternate place the marks X and O in one of the nine spaces in the Grid." +
                              "\nA player wins when they mark all three spaces of a row, column or diagonal of the grid." +
                              "\nAre you ready to play? Press any key to continue");
            Console.ReadKey();
            Console.Clear();

        }
    }
}

