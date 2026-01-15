namespace zadanie4;

class Program
{
    static void Main(string[] args)
    {
        for (int i = 0; i <= 9; i++)
        {
            Console.Write(i + "\t");
            // \t to znak tabulacji, aby się dobrze formatowało
            for (int j = 1; j <= 9; j++)
            {
                if (i > 0)
                {
                    Console.Write(i * j + "\t");
                }
                else
                {
                    Console.Write(j + "\t");
                }
            }
            Console.Write("\n");
        }
    }
}