namespace rozgrzewka;

class Program
{
    static void Main(string[] args)
    {
        int sum = 0;
        int countSum;
        Console.WriteLine("Podaj ile wartości chcesz ze sobą zsumować");
        countSum = int.Parse(Console.ReadLine());
        if (countSum < 2)
        {
            Console.WriteLine("Nieprawidłowa wartość");
            return;
        }
        Console.WriteLine("Podaj 1 wartość");
        sum += int.Parse(Console.ReadLine());
        Console.WriteLine("Podaj 2 wartość");
        sum += int.Parse(Console.ReadLine());
        if (countSum == 3)
        {
            Console.WriteLine("Podaj 3 wartość");
            sum += int.Parse(Console.ReadLine());
        }
        if (countSum >= 4)
        {
            Console.WriteLine("Podaj 3 wartość");
            sum += int.Parse(Console.ReadLine());
            Console.WriteLine("Podaj 4 wartość");
            sum += int.Parse(Console.ReadLine());
            if (countSum > 4)
            {
                Console.WriteLine("Przekroczono wartość maksymalnej sumy.");
                countSum = 4;
            }
        }
        Console.WriteLine($"Suma {countSum} podanych wartości wynosi {sum}");

        Console.ReadKey();

    }
}
