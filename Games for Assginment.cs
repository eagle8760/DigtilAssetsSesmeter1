using System;

class ArcadeApp
{
    static int player1Score = 0;
    static int player2Score = 0;

    static void Main(string[] args)
    {
        while (true)
        {
            CustomClear();
            Console.WriteLine("     ========================================");
            Console.WriteLine("                 WELCOME TO THE C# ARCADE         ");
            Console.WriteLine($"         SCORES -> P1: {player1Score} | P2/CPU: {player2Score}");
            Console.WriteLine("========================================");
            Console.WriteLine("1) Naughts & Crosses (PvP)");
            Console.WriteLine("2) Naughts & Crosses (vs CPU)");
            Console.WriteLine("3) Rock Paper Scissors (PvP)");
            Console.WriteLine("4) Rock Paper Scissors (vs CPU)");
            Console.WriteLine("Q) Quit");
            Console.WriteLine("----------------------------------------");
            Console.Write("Choice: ");

            string input = Console.ReadLine().ToUpper();
            if (input == "Q") break;

            switch (input)
            {
                case "1": PlayNaughtsandCrosses(isPvP: true); break;
                case "2": PlayNaughtsandCrosses(isPvP: false); break;
                case "3": PlayRPS(isPvP: true); break;
                case "4": PlayRPS(isPvP: false); break;
                default: Console.WriteLine("Invalid! Press any key..."); Console.ReadKey(); break;
            }
        }
    }

    // --- HELPER: SAFE CLEAR ---
    // This stops the [H [2J bug by using spaces instead of a system clear
    static void CustomClear()
    {
        try { Console.Clear(); } 
        catch { Console.WriteLine(new string('\n', 20)); }
    }

    // --- GAME: NOUGHTS & CROSSES ---
    static void PlayNaughtsandCrosses(bool isPvP)
    {
        char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        int turn = 1;
        bool active = true;

        while (active)
        {
            CustomClear();
            DrawBoard(board);
            char symbol = (turn % 2 != 0) ? 'X' : 'O';
            bool isCpuTurn = !isPvP && symbol == 'O';

            if (isCpuTurn)
            {
                Console.WriteLine("CPU is thinking...");
                System.Threading.Thread.Sleep(800);
                int move = GetSmartMove(board);
                board[move] = 'O';
            }
            else
            {
                Console.Write($"Player {symbol}, enter (1-9) or 'M' for menu: ");
                string moveInput = Console.ReadLine();
                if (moveInput?.ToUpper() == "M") return;
                if (int.TryParse(moveInput, out int m) && m >= 1 && m <= 9 && board[m - 1] != 'X' && board[m - 1] != 'O')
                    board[m - 1] = symbol;
                else { Console.WriteLine("Invalid! Press key..."); Console.ReadKey(); continue; }
            }

            if (CheckWin(board))
            {
                CustomClear(); DrawBoard(board);
                Console.WriteLine($"Player {symbol} Wins!");
                if (symbol == 'X') player1Score++; else player2Score++;
                active = false;
            }
            else if (turn++ == 9) { Console.WriteLine("Draw!"); active = false; }
        }
        Console.WriteLine("Press any key..."); Console.ReadKey();
    }

    // Smart AI: 1. Try to Win, 2. Block Opponent, 3. Random
    static int GetSmartMove(char[] b)
    {
        // Try to win or block in one move
        for (int i = 0; i < 9; i++)
        {
            if (b[i] != 'X' && b[i] != 'O')
            {
                char original = b[i];
                b[i] = 'O'; if (CheckWin(b)) return i; // Can I win?
                b[i] = 'X'; if (CheckWin(b)) { b[i] = original; return i; } // Must I block?
                b[i] = original;
            }
        }
        // Otherwise, random
        Random r = new Random();
        int move;
        do { move = r.Next(0, 9); } while (b[move] == 'X' || b[move] == 'O');
        return move;
    }

    static void DrawBoard(char[] b)
    {
        Console.WriteLine($" {b[0]} | {b[1]} | {b[2]} \n---|---|---\n {b[3]} | {b[4]} | {b[5]} \n---|---|---\n {b[6]} | {b[7]} | {b[8]} ");
    }

    static bool CheckWin(char[] b)
    {
        int[,] wins = { {0,1,2},{3,4,5},{6,7,8},{0,3,6},{1,4,7},{2,5,8},{0,4,8},{2,4,6} };
        for (int i = 0; i < 8; i++)
            if (b[wins[i,0]] == b[wins[i,1]] && b[wins[i,1]] == b[wins[i,2]]) return true;
        return false;
    }

    // --- GAME: ROCK PAPER SCISSORS ---
    static void PlayRPS(bool isPvP)
    {
        while (true)
        {
            CustomClear();
            Console.WriteLine(isPvP ? "--- RPS (PvP) ---" : "--- RPS (vs CPU) ---");
            Console.WriteLine("1: Rock, 2: Paper, 3: Scissors, M: Menu");

            Console.Write("P1 Choice: ");
            string p1In = Console.ReadLine();
            if (p1In.ToUpper() == "M") return;
            if (!int.TryParse(p1In, out int p1)) continue;

            int p2;
            if (isPvP)
            {
                Console.Write("P2 Choice (Type and hit Enter): ");
                Console.ForegroundColor = Console.BackgroundColor; 
                int.TryParse(Console.ReadLine(), out p2);
                Console.ResetColor();
            }
            else p2 = new Random().Next(1, 4);

            string[] names = { "", "Rock", "Paper", "Scissors" };
            if (p1 < 1 || p1 > 3 || p2 < 1 || p2 > 3) { Console.WriteLine("Invalid input!"); System.Threading.Thread.Sleep(1000); continue; }

            Console.WriteLine($"P1: {names[p1]} vs {(isPvP ? "P2" : "CPU")}: {names[p2]}");

            if (p1 == p2) Console.WriteLine("Tie!");
            else if ((p1 == 1 && p2 == 3) || (p1 == 2 && p2 == 1) || (p1 == 3 && p2 == 2))
            {
                Console.WriteLine("P1 Wins!"); player1Score++;
            }
            else { Console.WriteLine($"{(isPvP ? "P2" : "CPU")} Wins!"); player2Score++; }

            Console.WriteLine("\nPress 'M' for menu, or any other key to play again...");
            if (Console.ReadLine().ToUpper() == "M") break;
        }
    }
}
