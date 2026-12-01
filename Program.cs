while (true)
{
    GooiDobbelstenen();

    Console.WriteLine();
    Console.WriteLine("Enter = opnieuw gooien, andere toets = afsluiten");

    ConsoleKeyInfo toets = Console.ReadKey(true);

    if (toets.Key != ConsoleKey.Enter)
    {
        break;
    }

    Console.Clear();
}

void GooiDobbelstenen()
{
   int zijden = VraagDobbelsteen();
   int aantal = VraagAantal();

   int totaal = 0;

   for (int i = 1; i <= aantal; i++)
    {
        int worp = Random.Shared.Next(1, zijden + 1);
        Console.WriteLine($"d{zijden} #{i}: {worp}");
        totaal += worp;
    }

    Console.WriteLine($"Totaal: {totaal}");
}

int VraagDobbelsteen()
{
    int[] toegestaan = { 3, 4, 6, 8, 10, 12, 20 };

    while (true)
    {
        Console.Write("Welke dobbelsteen wil je gooien? (d3, d4, d6, d8, d10, d12, d20) ");
        string invoer = (Console.ReadLine() ?? "").Trim().ToLower().TrimStart('d');

        if (int.TryParse(invoer, out int zijden) && toegestaan.Contains(zijden))
        {
            return zijden;
        }

        Console.WriteLine("Kies een geldige dobbelsteen: d3, d4, d6, d8, d10, d12 of d20.");
    }
}

int VraagAantal()
{
    while (true)
    {
        Console.Write("Hoeveel dobbelstenen wil je gooien? ");

        if (int.TryParse(Console.ReadLine(), out int aantal) && aantal > 0)
        {
            return aantal;
        }

        Console.WriteLine("Dat is geen geldig getal, probeer opnieuw.");
    }
}