
namespace Sudoku
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Latin négyzet

            // Egy megoldás
            List<List<int>> s1 = [ [0, 0, 0],
                                   [2, 3, 0],
                                   [3, 0, 0] ];

            List<List<int>> s2 = [ [ 0, 0, 3, 0, 0 ],
                                   [ 0, 0, 0, 5, 1 ],
                                   [ 0, 4, 0, 1, 2 ],
                                   [ 0, 0, 1, 2, 0 ],
                                   [ 0, 0, 0, 0, 0 ] ];

            // Sudoku (1) VS Latin négyzet (4)
            List<List<int>> s3 = [ [ 1, 2, 9, 3, 6, 7, 4, 5, 8 ],
                                   [ 5, 7, 4, 2, 8, 1, 6, 3, 9 ],
                                   [ 6, 0, 8, 5, 9, 4, 7, 2, 0 ],
                                   [ 8, 5, 1, 7, 3, 2, 9, 6, 4 ],
                                   [ 9, 6, 0, 4, 0, 8, 3, 1, 2 ],
                                   [ 2, 4, 3, 9, 1, 6, 8, 7, 5 ],
                                   [ 3, 9, 6, 8, 2, 5, 1, 4, 7 ],
                                   [ 4, 0, 0, 6, 0, 9, 2, 8, 0 ],
                                   [ 7, 8, 2, 1, 4, 3, 5, 9, 6 ] ];

            // Nincs megoldás
            List<List<int>> s4 = [ [ 2, 0, 1 ],
                                   [ 0, 1, 2 ],
                                   [ 3, 0, 0 ] ];

            List<List<int>> s5 = [ [ 0, 0, 0, 0, 4 ],
                                   [ 0, 0, 0, 0, 1 ],
                                   [ 0, 5, 4, 0, 0 ],
                                   [ 0, 0, 0, 5, 0 ],
                                   [ 0, 0, 0, 4, 3 ] ];

            //BacktrackLatin(s3, 0, 0);
            // Vigyázat! Kéne ellenőrizni az eredeti feladványt is!
            // Backtrack(s3, 0, 0);
            BacktrackSearch(s3, 0, 0); // Csak 1 megoldást adjon
        }

        static bool BacktrackSearch(List<List<int>> board, int i, int j)
        {
            bool finished = i == board.Count;
            if (finished)
            {
                Show(board);
                return true;
            }

            if (board[i][j] != 0) // Volt itt eredetileg érték
            {
                if (Call(board, i, j)) return true;
                return false;
            }

            for (int k = 1; k <= board.Count; k++) // Minden lehetséges számot kipróbálunk
            {
                if (IsValidLatin(board, i, j, k))
                {
                    Step(board, i, j, k);
                    if (Call(board, i, j)) return true;
                    Back(board, i, j);
                }
            }
            return false;
        }

        // Meg tudjuk-e oldani az (i, j)-ről továbblépve?
        static bool Call(List<List<int>> board, int i, int j)
        {
            if (j < board.Count - 1)
            {
                if (BacktrackSearch(board, i, j + 1)) return true;
            }
            else
            {
                if (BacktrackSearch(board, i + 1, 0)) return true;
            }
            return false;
        }

        static void Backtrack(List<List<int>> board, int i, int j)
        {
            bool finished = i == board.Count;
            if (finished)
            {
                Show(board);
                return;
            }

            if (board[i][j] != 0) // Volt itt eredetileg érték
            {
                if (j < board.Count - 1) Backtrack(board, i, j + 1);
                else Backtrack(board, i + 1, 0);
                return;
            }

            for (int k = 1; k <= board.Count; k++) // Minden lehetséges számot kipróbálunk
            {
                if (IsValid(board, i, j, k))
                {
                    Step(board, i, j, k);
                    if (j < board.Count - 1) Backtrack(board, i, j + 1); // jobbra
                    else Backtrack(board, i + 1, 0); // lefelé
                    Back(board, i, j);
                }
            }
        }

        private static bool IsValid(List<List<int>> board, int i, int j, int k)
        {
            if (board[i].Any(e => e == k)) return false; // sor ütközés
            if (board.Any(r => r[j] == k)) return false; // oszlop ütközés
            // Gond: ha az (i, j) cella 3x3-as négyzetében már van "k"
            int rStart = i / 3 * 3;
            int cStart = j / 3 * 3;
            for (int r = rStart; r < rStart+3; r++)
            {
                for (int c = cStart; c < cStart+3; c++)
                {
                    if (board[r][c] == k) return false;
                }
            }
            return true;
        }

        static void BacktrackLatin(List<List<int>> board, int i, int j)
        {
            bool finished = i == board.Count;
            if (finished)
            {
                Show(board);
                return;
            }

            if (board[i][j] != 0) // Volt itt eredetileg érték
            {
                if (j < board.Count-1) BacktrackLatin(board, i, j + 1);
                else BacktrackLatin(board, i + 1, 0);
                return;
            }

            for (int k = 1; k <= board.Count; k++) // Minden lehetséges számot kipróbálunk
            {
                if (IsValidLatin(board, i, j, k))
                {
                    Step(board, i, j, k);
                    if (j < board.Count-1) BacktrackLatin(board, i, j + 1); // jobbra
                    else BacktrackLatin(board, i + 1, 0); // lefelé
                    Back(board, i, j);
                }
            }
        }

        // Gond: i. sorban már van k érték
        // Gond: j. oszlopban már van k érték
        private static bool IsValidLatin(List<List<int>> board, int i, int j, int k)
        {
            if (board[i].Any(e => e == k)) return false; // sor ütközés
            if (board.Any(r => r[j] == k)) return false; // oszlop ütközés
            return true;
        }

        private static void Back(List<List<int>> board, int i, int j)
        {
            board[i][j] = 0;
        }

        // i. sor j. elemeként szúrjuk be a k számot
        private static void Step(List<List<int>> board, int i, int j, int k)
        {
            board[i][j] = k;
        }

        static void Show(List<List<int>> board)
        {
            foreach (var row in board)
            {
                foreach (var item in row)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
