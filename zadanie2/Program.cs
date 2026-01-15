namespace zadanie2;

class Program
{
    static void Main(string[] args)
    {
        // WERSJA PODSTAWOWA

        Console.WriteLine("Program wyświetlający wszystkie liczby podzielne przez 17 mniejsze od 5000");
        for (int i = 1; i <= 5000; i++)
        {
            if (i % 17 == 0)
            {
                Console.WriteLine($"Liczba podzielna przez 17: {i}");
            }
        }
        Console.WriteLine("\n\n");
        // WERSJA ROZSZERZONA
        
        for (int i = 1; i <= 5000; i+=17)
        {

                Console.WriteLine($"Liczba podzielna przez 17: {i}");
        }
    }
}
