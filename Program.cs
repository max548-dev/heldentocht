Verteller.Zeg("Het dorp Eikendal is in rep en roer.", 1200);
Verteller.Zeg("Elke nacht verdwijnen er mensen, en elke ochtend liggen er sporen naar de oude kerker.", 1500);
Verteller.Zeg("Niemand durft erheen. Behalve één iemand...", 1500);
Console.WriteLine();

string naam = VraagNaam();
Held held = new Held(naam, 20, 12, 8);

Console.WriteLine();
Verteller.Zeg($"{held.Naam} trekt het zwaard en loopt de kerker in...", 1500);
Verteller.Scheiding();

int verslagen = 0;
const int GevechtenTotBaas = 5;
bool gewonnen = false;

while (held.IsLevend())
{
    bool isBaas = verslagen == GevechtenTotBaas;
    Monster monster = isBaas ? MonsterGenerator.Eindbaas() : MonsterGenerator.Willekeurig();

    if (isBaas)
    {
        Verteller.Zeg($"{held.Naam} komt bij een enorme stenen deur. Hierachter moet het zijn...", 1500);
        Verteller.Zeg($"{held.Naam} haalt diep adem en verzamelt alle kracht.", 1200);
        held.Genees(held.MaxHp);
        Console.WriteLine();
    }

    Verteller.Zeg(monster.WillekeurigeIntro(), 1500);
    Console.WriteLine();

    int ronde = 1;

    while (held.IsLevend() && monster.IsLevend())
    {
        Verteller.Zeg($"--- Ronde {ronde} ---");
        
        while (true)
        {
            Console.WriteLine($"[A] Aanvallen   [D] Drankje drinken ({held.Drankjes} over)");
            ConsoleKey keuze = Console.ReadKey(true).Key;

            if (keuze == ConsoleKey.A)
            {
                held.ValAan(monster);
                break;
            }

            if (keuze == ConsoleKey.D && held.DrinkDrankje())
            {
                break;
            }
        }

        if (!monster.IsLevend()) break;

        monster.ValAan(held);

        ronde++;
        Console.WriteLine();
    }

    if (!held.IsLevend()) break;

    verslagen++;

    if (isBaas)
    {
        gewonnen = true;
        break;
    }

    Verteller.Zeg($"{held.Naam} heeft de {monster.Naam} verslagen! (totaal: {verslagen})", 1200);

    Verteller.Zeg($"{held.Naam} neemt even rust...", 1000);
    held.Genees(Dobbelsteen.Gooi(8));

    Console.WriteLine();
    Console.WriteLine("Druk op een toets voor het volgende gevecht...");
    Console.ReadKey(true);
    
    Verteller.Scheiding();
}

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

string VraagNaam()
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