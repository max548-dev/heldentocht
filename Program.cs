Held held = new Held("Max", 20, 12, 8);
int verslagen = 0;

while (held.IsLevend())
{
    Monster monster = MonsterGenerator.Willekeurig();

    Verteller.Zeg($"Een {monster.Naam} springt tevoorschijn!", 1200);
    Console.WriteLine();

    int ronde = 1;

    while (held.IsLevend() && monster.IsLevend())
    {
        Verteller.Zeg($"--- Ronde {ronde} ---");
        Console.WriteLine("Druk op een toets om aan te vallen...");
        Console.ReadKey(true);

        held.ValAan(monster);

        if (!monster.IsLevend()) break;

        monster.ValAan(held);

        ronde++;
        Console.WriteLine();
    }

    if (!held.IsLevend()) break;

    verslagen++;
    Verteller.Zeg($"{held.Naam} heeft de {monster.Naam} verslagen! (totaal: {verslagen})", 1200);

    Verteller.Zeg($"{held.Naam} neemt even rust...", 1000);
    held.Genees(Dobbelsteen.Gooi(8));

    Console.WriteLine();
    Console.WriteLine("Druk op een toets voor het volgende gevecht...");
    Console.ReadKey(true);
    Console.Clear();
}

Console.WriteLine();
Verteller.Zeg($"{held.Naam} is gevallen... GAME OVER.", 1200);
Verteller.Zeg($"Je hebt {verslagen} monster(s) verslagen!");

Console.WriteLine();
Console.WriteLine("Druk op een toets om af te sluiten...");
Console.ReadKey(true);
