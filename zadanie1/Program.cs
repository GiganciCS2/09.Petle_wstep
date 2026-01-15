namespace zadanie1;

class Program
{
    static void Main(string[] args)
    {
        int sum = 0;
        int countSum;
        Console.WriteLine("Podaj ile wartości chcesz ze sobą zsumować");
        countSum = int.Parse(Console.ReadLine());
        for (int i = 0; i < countSum; i++)
        {
            Console.WriteLine($"Podaj {i + 1} wartość");
            sum += int.Parse(Console.ReadLine());
        }
        Console.WriteLine($"Suma {countSum} podanych wartości wynosi {sum}");

    }
}
