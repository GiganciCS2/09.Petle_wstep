namespace zadanie3;

class Program
{
    static void Main(string[] args)
    {
        // WERSJA PODSTAWOWA
        Console.WriteLine("Podaj dodatni wykładnik");
        int wykladnik = int.Parse(Console.ReadLine());
        if (wykladnik > 0)
        {
            int potega = 1;
            for (int i = 1; i <= wykladnik; i++)
            {
                potega = potega * 2;
                Console.WriteLine($"2 do {i} = {potega}");
            }
        }
        // WERSJA ROZSZERZONA

        int wykladnik = 0;
        bool poprawneDane = false;

        while (!poprawneDane)
        {
            Console.WriteLine("Podaj dodatni wykładnik (liczba całkowita > 0):");

            try
            {
                wykladnik = int.Parse(Console.ReadLine());

                if (wykladnik > 0)
                {
                    poprawneDane = true; // dane są poprawne
                }
                else
                {
                    Console.WriteLine("Wartość musi być większa od zera. Spróbuj ponownie.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("To nie jest liczba całkowita. Spróbuj ponownie.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Podana liczba jest za duża lub za mała. Spróbuj ponownie.");
            }
        }

        // Obliczanie kolejnych potęg liczby 2
        int potega = 1;
        for (int i = 1; i <= wykladnik; i++)
        {
            potega = potega * 2;
            Console.WriteLine($"2 do {i} = {potega}");
        }
    }
}
