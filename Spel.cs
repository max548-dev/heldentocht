class Spel
{
    private const int GevechtenTotBaas = 5;

    private readonly Held held;
    private readonly List<Rol> rollen = DataLader.Laad<List<Rol>>("rollen.json");
    private int verslagen = 0;

    public Spel()
    {
        VertelIntro();
        string naam = VraagNaam();
        Rol rol = KiesRol();
        held = new Held(naam, rol);
    }

    public void Start()
    {
        Console.WriteLine();
        Verteller.Zeg($"{held.Naam} trekt het zwaard en loopt de kerker in.", 1500);
        Verteller.Scheiding();

        bool gewonnen = false;

        while (held.IsLevend())
        {
            bool isBaas = verslagen == GevechtenTotBaas;

            if (isBaas)
            {
                BereidBaasVoor();
            }

            Monster monster = isBaas ? MonsterGenerator.Eindbaas() : MonsterGenerator.Willekeurig();
            SpeelGevecht(monster);

            if (!held.IsLevend()) break;

            verslagen++;

            if (isBaas)
            {
                gewonnen = true;
                break;
            }

            RustUit(monster);
        }

        Einde(gewonnen);
    }

    private void VertelIntro()
    {
        Verteller.Zeg("Het dorp Eikendal is in rep en roer.", 1200);
        Verteller.Zeg("Elke nacht verdwijnen er mensen, en elke ochtend liggen er sporen naar de oude kerker.", 1500);
        Verteller.Zeg("Niemand durft erheen. Behalve één iemand...", 1500);
        Console.WriteLine();
    }

    private string VraagNaam()
    {
        while (true)
        {
            Console.Write("Hoe heet je held? ");
            string invoer = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(invoer))
            {
                return invoer;
            }

            Console.WriteLine("Je held heeft toch wel een naam?");
        }
    }

    private Rol KiesRol()
{
    Console.WriteLine();
    Console.WriteLine("Kies een rol:");

    for (int i = 0; i < rollen.Count; i++)
    {
        Rol rol = rollen[i];
        Console.WriteLine($"[{i + 1}] {rol.Naam} (HP {rol.MaxHp}, verdediging {rol.Verdediging}, d{rol.SchadeDobbelsteen})");
        Console.WriteLine($"    {rol.Beschrijving}");
    }

    while (true)
    {
        Console.Write("Jouw keuze: ");

        if (int.TryParse(Console.ReadLine(), out int keuze) && keuze >= 1 && keuze <= rollen.Count)
        {
            Rol gekozen = rollen[keuze - 1];
            Verteller.Zeg($"Je kiest de {gekozen.Naam.ToLower()}.");
            return gekozen;
        }

        Console.WriteLine($"Kies een nummer van 1 tot en met {rollen.Count}.");
    }
}

    private void BereidBaasVoor()
    {
        Verteller.Zeg($"{held.Naam} komt bij een enorme stenen deur. Hierachter moet het zijn...", 1500);
        Verteller.Zeg($"{held.Naam} haalt diep adem en verzamelt alle kracht.", 1200);
        held.Genees(held.MaxHp);
        Console.WriteLine();
    }

    private void SpeelGevecht(Monster monster)
    {
        Verteller.Zeg(monster.WillekeurigeIntro(), 1500);
        Console.WriteLine();

        int ronde = 1;

        while (held.IsLevend() && monster.IsLevend())
        {
            Verteller.Zeg($"--- Ronde {ronde} ---");

            KiesActie(monster);

            if (!monster.IsLevend()) break;

            monster.ValAan(held);

            ronde++;
            Console.WriteLine();
        }
    }

    private void KiesActie(Monster monster)
    {
        while (true)
        {
            Console.WriteLine($"[A] Aanvallen   [D] Drankje drinken ({held.Drankjes} over)");
            ConsoleKey Keuze = Console.ReadKey(true).Key;

            if (Keuze == ConsoleKey.A)
            {
                held.ValAan(monster);
                break;
            }

            if (Keuze == ConsoleKey.D && held.DrinkDrankje())
            {
                break;
            }
        }
    }

    private void RustUit(Monster monster)
    {
        Console.WriteLine();
        Verteller.Zeg($"{held.Naam} heeft de {monster.Naam} verslagen! (totaal: {verslagen})", 1200);
        Console.WriteLine();

        Verteller.Zeg($"{held.Naam} neemt even rust...", 1000);
        held.Genees(Dobbelsteen.Gooi(8));

        Console.WriteLine();
        Console.WriteLine("Druk op een toets voor het volgende gevecht...");
        Console.ReadKey(true);

        Verteller.Scheiding();
    }

    private void Einde(bool gewonnen)
    {
        Verteller.Scheiding();

        if (gewonnen)
        {
            Verteller.Zeg("De minotaurus valt met een dreun op de grond.", 1500);
            Verteller.Zeg($"{held.Naam} heeft het gedaan! Eikendal is gered!", 1500);
            Verteller.Zeg("*** GEFELICITEERD, JE HEBT GEWONNEN! ***", 1500);
        }
        else
        {
            Verteller.Zeg($"{held.Naam} is gevallen... GAME OVER.", 1200);
            Verteller.Zeg($"Je hebt {verslagen} monster(s) verslagen!");
        }

        Console.WriteLine();
        Console.WriteLine("Druk op een toets om af te sluiten...");
        Console.ReadKey(true);
    }
}