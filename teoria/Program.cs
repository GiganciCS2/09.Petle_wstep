namespace teoria;

class Program
{
    static void Main(string[] args)
    {
        // for (int a = 0; a < 5; a++)
        // {
        //     Console.WriteLine($"{a}. Hello World!");
        // }

        // for (int i = 0; i <= 100; i++)
        // {
        //     Console.WriteLine($"to już {i} metr");
        // }


        // DateTime start = DateTime.Now;
        // for (int i = 1; i <= 10000; i++)
        // {
        //     Console.WriteLine(i);
        // }
        // DateTime koniec = DateTime.Now;
        // Console.WriteLine($"Data rozpoczęcia wpisywania {start}");
        // Console.WriteLine($"Data zakończenia wypisywania {koniec}");

        for (int i = 1; i <= 5; i++)
        {
            for (int j = 1; j <= 5; j++)
            {
                Console.WriteLine($"i = {i}, j = {j}");

            }
            Console.WriteLine("\n");
        }
    }
}
