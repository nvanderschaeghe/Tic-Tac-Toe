namespace Tic_Tac_Toe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int ARRAY_ROWS = 3;
            const int ARRAY_COLIMS = 3;
            int[,] array2D = new int[ARRAY_ROWS, ARRAY_COLIMS];
            int rowLocation = UI.GetUserIntegerInput("Select the row you want to play on");
            int columnlocation = UI.GetUserIntegerInput("Select the column you want to play on");
        }
    }
}
