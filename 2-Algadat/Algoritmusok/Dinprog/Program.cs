namespace Dinprog
{
    internal class Program
    {
        // Dinamikus programozás
        // 1. Felosztani a problémát kisebb problémákra.
        // 2. Eltároljuk a részproblémák megoldásait (ne kelljen újra kiszámolni).
        // 3. Előállítani az eredeti probléma megoldását a kisebbekből.

        static void Main(string[] args)
        {
            int n = 50;
            //Console.WriteLine($"FibR({n}) = " + FibR(n));
            //Console.WriteLine($"Fib({n}) = " + Fib(n));

            // 5 sor, 7 oszlop
            // Hányféleképpen juthatunk a bal felsőből a jobb alsó sarokba (J, L)
            //Console.WriteLine($"Paths(5, 7) = {Paths(5, 7)}");

            //Console.WriteLine($"Bin(10, 4) = {Bin(10, 4)}");

            // Bal felső sarokból jobb alsóba akarunk jutni.
            // Cél: minimális költségű utat használni
            List<List<int>> costs = [[1, 3, 2, 8],
                                     [4, 2, 1, 3],
                                     [2, 5, 2, 1],
                                     [6, 2, 4, 1]];
            MinPaths(costs);
        }

        // opt[i, j]: az (i, j) pontba mi az optimális (legolcsóbb) útvonal?
        private static void MinPaths(List<List<int>> costs)
        {
            int n = costs.Count;
            int k = costs[0].Count;
            int[,] opt = new int[n, k];
            char[,] d = new char[n, k];

            // Bal felső sarok
            opt[0, 0] = costs[0][0];
            d[0, 0] = '-';

            // 1. oszlop
            for (int i = 1; i < n; i++)
            {
                opt[i, 0] = opt[i - 1, 0] + costs[i][0];
                d[i, 0] = 'T';
            }

            // 1. sor
            for (int j = 1; j < k; j++)
            {
                opt[0, j] = opt[0, j - 1] + costs[0][j];
                d[0, j] = 'L';
            }

            // Táblázat feltöltése
            for (int i = 1; i < n; i++)
            {
                for (int j = 1; j < k; j++)
                {
                    int left = opt[i, j - 1];
                    int top = opt[i - 1, j];
                    if (left < top)
                    {
                        opt[i, j] = left + costs[i][j];
                        d[i, j] = 'L';
                    }
                    else
                    {
                        opt[i, j] = top + costs[i][j];
                        d[i, j] = 'T';
                    }
                    //opt[i, j] = Math.Min(left, top) + costs[i][j];
                }
            }

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    Console.Write(opt[i, j].ToString().PadLeft(4, ' '));
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < k; j++)
                {
                    Console.Write(d[i, j].ToString().PadLeft(4, ' '));
                }
                Console.WriteLine();
            }
        }

        // Bin(n, k): n alatt k
        // Mj: k <= n (mindig)
        // b[n, k]: n alatt k értéke
        static int Bin(int n, int k)
        {
            int[,] b = new int[n + 1, k + 1];

            // 1. oszlop (n alatt 0 => 1)
            for (int i = 0; i <= n; i++)
            {
                b[i, 0] = 1;
            }

            // 2. átló (n alatt n => 1)
            //for (int j = 0; j < k; j++)
            //{
            //    b[j, j] = 1;
            //}

            // Maradék táblázat feltöltése
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= Math.Min(i, k); j++)
                {
                    b[i, j] = b[i - 1, j] + b[i - 1, j - 1];
                }
            }

            for (int i = 0; i <= n; i++)
            {
                for (int j = 0; j <= Math.Min(i, k); j++)
                {
                    Console.Write(b[i, j].ToString().PadLeft(4, ' '));
                }
                Console.WriteLine();
            }

            return b[n, k];
        }

        // O(r*c)
        static int Paths(int r, int c)
        {
            int[,] m = new int[r, c];

            // Bal felső sarok
            m[0, 0] = 1;

            // 1. sor
            for (int j = 1; j < c; j++)
            {
                m[0, j] = 1;
            }

            // 1. oszlop
            for (int i = 1; i < r; i++)
            {
                m[i, 0] = 1;
            }

            // Maradék táblázat
            for (int i = 1; i < r; i++)
            {
                for (int j = 1; j < c; j++)
                {
                    // Felülről VAGY Balról érkeztünk
                    m[i, j] = m[i - 1, j] + m[i, j - 1];
                }
            }

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    //Console.Write($"{m[i, j], 4}");
                    Console.Write(m[i,j].ToString().PadLeft(4, ' '));
                }
                Console.WriteLine();
            }

            return m[r-1, c-1];
        }

        // Futási idő: O(n)
        // Memória: O(n)
        // f[k]: a "k". Fibonacci szám
        static double Fib(int n)
        {
            double[] f = new double[n+1];
            f[0] = 0; // báziskritérium => kezdő értékek
            f[1] = 1;
            for (int i = 2; i <= n; i++)
            {
                f[i] = f[i - 1] + f[i - 2];
            }
            Console.WriteLine(string.Join(";", f));
            return f[n];
        }

        // Futási idő: O(2^n)
        static int FibR(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;
            return FibR(n - 1) + FibR(n - 2);
        }
    }
}
