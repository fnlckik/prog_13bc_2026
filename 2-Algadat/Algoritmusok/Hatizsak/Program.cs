
namespace Hatizsak
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using StreamReader sr = new("../../../Forras/be1.txt");
            int k = int.Parse(sr.ReadLine()!.Split(" ")[1]);
            List<int> weights = sr.ReadLine()!.Split(" ").Select(int.Parse).ToList();
            List<int> values = sr.ReadLine()!.Split(" ").Select(int.Parse).ToList();
            Backpack(k, weights, values);
        }

        private static void Backpack(int k, List<int> weights, List<int> values)
        {
            int n = weights.Count;
            int[,] opt = new int[n+1, k+1];

            opt[0, 0] = 0;

            // 1. oszlop
            for (int i = 1; i <= n; i++)
            {
                opt[i, 0] = 0;
            }

            // 1. sor
            for (int j = 1; j <= k; j++)
            {
                opt[0, j] = 0;
            }

            // Táblázat feltöltése
            for (int i = 1; i <= n; i++) // i: utolsó tárgy
            {
                for (int j = 1; j <= k; j++) // j: kapacitások
                {
                    // Felhasználom az utolsó tárgyat?
                    int choose = int.MinValue; //-1;
                    if (j - weights[i-1] >= 0)
                    {
                        choose = values[i-1] + opt[i - 1, j - weights[i-1]];
                    }

                    // Nem használom fel?
                    int discard = opt[i - 1, j];
                    opt[i, j] = Math.Max(choose, discard);
                }
            }

            for (int i = 0; i < n+1; i++)
            {
                for (int j = 0; j < k+1; j++)
                {
                    Console.Write(opt[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
