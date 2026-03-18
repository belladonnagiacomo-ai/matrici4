namespace matrici4
{
    internal class Program
    {
        static int[,] trasposta(int[,] m)
        {
            
            int[,] mt = new int[m.GetLength(1), m.GetLength(0)];
            int nr = mt.GetLength(0);
            int nc = mt.GetLength(1);
            for (int r = 0;  r < nr; r++)
            {
                for(int c = 0;  c < nc; c++)
                {
                    mt[r, c] = m[c, r];
                    Console.Write(mt[r, c]+" ");
                }
                Console.WriteLine();
            }
            return mt;
        }
        static void Main(string[] args)
        {
            int[,] m = { { 1, 6 }, { 4, 3 }, { 8, 15 } };
            
            trasposta(m);
        }
    }
}
