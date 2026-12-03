
namespace Kincs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<List<int>> board = File.ReadLines("../../../Forrás/be2.txt").Skip(1).Select(r => r.Split(" ").Select(int.Parse).ToList()).ToList();
            //int[,] matrix = new int[5, 7];
            //int[][] m = File.ReadLines("../../../Forrás/be1.txt").Skip(1).Select(r => r.Split(" ").Select(int.Parse).ToArray()).ToArray();
            //Console.WriteLine(string.Join("\n", board.Select(r => string.Join(" ", r))));
            Console.WriteLine();
            Treasure(board);
        }

        private static void Treasure(List<List<int>> board)
        {
            int n = board.Count;
            int m = board[0].Count;
            int[,] opt = new int[n, m];
            //int rowCount = opt.GetLength(0);
            //int colCount = opt.GetLength(1);
            //Console.WriteLine($"{rowCount}, {colCount}");

            opt[0, 0] = board[0][0];

            // 1. oszlop
            for (int i = 1; i < n; i++)
            {
                // El tudok jutni ide?
                if (board[i][0] == -1 || opt[i - 1, 0] == -1) opt[i, 0] = -1;
                else opt[i, 0] = opt[i - 1, 0] + board[i][0];
            }

            // 1. sor
            for (int j = 1; j < m; j++)
            {
                if (board[0][j] == -1 || opt[0, j - 1] == -1) opt[0, j] = -1;
                else opt[0, j] = opt[0, j - 1] + board[0][j];
            }

            // Táblázat feltöltése
            for (int i = 1; i < n; i++)
            {
                for (int j = 1; j < m; j++)
                {
                    // Elérhetetlen mező: csapda VAGY elérhetetlen a fenti és a balra lévő mező is.
                    if (board[i][j] == -1 || opt[i - 1, j] == -1 && opt[i, j - 1] == -1) opt[i, j] = -1;
                    else opt[i, j] = Math.Max(opt[i - 1, j], opt[i, j - 1]) + board[i][j];
                }
            }

            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < m; j++)
            //    {
            //        Console.Write(opt[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            Console.WriteLine(opt[n-1, m-1]);

            // Útvonal visszakeresése
            int r = n - 1; // jobb alsó sarokból indulunk
            int c = m - 1;
            Stack<char> stack = [];
            while (!(r == 0 && c == 0)) // bal felső sarokba megyünk
            {
                if (r == 0) // Már az 1. sorban vagyunk
                {
                    stack.Push('J');
                    c--;
                }
                else if (c == 0) // 1. oszlopban vagyunk
                {
                    stack.Push('L');
                    r--;
                }
                else if (opt[r, c - 1] > opt[r - 1, c])
                {
                    stack.Push('J');
                    c--;
                }
                else
                {
                    stack.Push('L');
                    r--;
                }
            }

            Console.WriteLine(string.Join("", stack));
        }
    }
}
