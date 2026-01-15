namespace zadanie5;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("**PALINDROMY** \nPodaj słowo do sprawdzenia:");
        string slowo = Console.ReadLine().ToLower();
        for (int i = 0; i < slowo.Length; i++)
        {
            if (slowo[i] != slowo[slowo.Length - 1 - i])
            {
                Console.WriteLine($"{slowo} nie jest palindromem");
                break;
            }
            if (i == slowo.Length - 1)
            {
                Console.WriteLine($"{slowo} jest palindromem");
            }
        }
    }
}
