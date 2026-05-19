class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=========================");
        Console.WriteLine("  BOARD GAMES");
        Console.WriteLine("=========================");
        Console.WriteLine();
        Console.WriteLine("Choose a game:");
        Console.WriteLine("1. Tic-Tac-Toe");
        Console.WriteLine("2. Numerical Tic-Tac-Toe");
        Console.WriteLine("3. Notakto");
        Console.WriteLine("4. Gomoku");
        Console.WriteLine("5. Connect Four");
        Console.WriteLine();
        Console.Write("Enter your choice (1-5): ");

        string input = Console.ReadLine();
        int choice = 0;
        int.TryParse(input, out choice);

        Console.WriteLine();

        // run the chosen game
        if (choice == 1)
        {
            Console.WriteLine("Tic-Tac-Toe coming soon!");
            // TicTacToeGame game = new TicTacToeGame();
            // game.Play();
        }
        else if (choice == 2)
        {
            Console.WriteLine("Numerical Tic-Tac-Toe coming soon!");
            // NumericalGame game = new NumericalGame();
            // game.Play();
        }
        else if (choice == 3)
        {
            NotaktoGame game = new NotaktoGame();
            game.Play();
        }
        else if (choice == 4)
        {
            Console.WriteLine("Gomoku coming soon!");
            // GomokuGame game = new GomokuGame();
            // game.Play();
        }
        else if (choice == 5)
        {
            Console.WriteLine("Connect Four coming soon!");
            // ConnectFourGame game = new ConnectFourGame();
            // game.Play();
        }
        else
        {
            Console.WriteLine("Invalid choice! Please restart and enter 1-5.");
        }

        Console.WriteLine();
        Console.WriteLine("Thanks for playing!");
        Console.ReadLine();
    }
}