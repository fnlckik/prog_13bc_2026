namespace Tarsasjatek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> fields = File.ReadAllLines("../../../Forras/be2.txt").Skip(1).First().Split(" ").Select(e => int.Parse(e) - 1).ToList();
            //Console.WriteLine(string.Join(" ", fields));
            //Console.WriteLine(StepsCount(fields, 0));
            Console.WriteLine(StepsDp(fields));
        }

        // f[i]: az i. mezőre legkevesebb hány lépés kell? (i=0..n-1)
        // origin[i]: az i. mezőre vezető (egyik) leggyorsabb út honnan jön?
        // Futási idő: O(n)
        // Memória igény: O(n)
        private static int StepsDp(List<int> fields)
        {
            int n = fields.Count;
            int[] f = new int[n];
            int[] origin = new int[n];
            
            //f[0] = 0;
            for (int i = 0; i < n; i++)
            {
                f[i] = i;
                origin[i] = i - 1;
            }

            for (int i = 1; i < n; i++)
            {
                // Tudunk i. mezőre gyorsabban előző mezőről (lépés)
                int step = f[i-1] + 1;
                if (step < f[i])
                {
                    f[i] = step;
                    origin[i] = i - 1;
                }

                // Tudunk field[i]. mezőre gyorsabban (ugrás)
                if (fields[i] > i && f[i] + 1 < f[fields[i]])
                {
                    f[fields[i]] = f[i] + 1;
                    origin[fields[i]] = i;
                }
            }

            Console.WriteLine(string.Join(' ', f));
            Console.WriteLine(string.Join(' ', origin));

            int current = n-1;
            while (current >= 0)
            {
                Console.Write(current+1 + " <-- ");
                current = origin[current];
            }
            Console.WriteLine();

            return f[n-1];
        }

        // Hány lépés az i. mezőről az utolsóra jutni?
        // Futási idő: O(2^n)
        // Memória igény: O(1)
        static int StepsCount(List<int> fields, int i)
        {
            if (i == fields.Count - 1) return 0;
            int step = 1 + StepsCount(fields, i + 1);
            int jump = int.MaxValue;
            if (fields[i] > i)
            {
                jump = 1 + StepsCount(fields, fields[i]);
            }
            return Math.Min(step, jump);
        }
    }
}
