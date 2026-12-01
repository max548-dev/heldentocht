Held held = new Held("Max", 20, 12, 8);
Monster monster = new Monster("Goblin", 12, 10, 6);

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

Console.WriteLine();
if (held.IsLevend())
{
    Verteller.Zeg($"{held.Naam} heeft de {monster.Naam} verslagen!");
}
else
{
    Verteller.Zeg($"{held.Naam} is gevallen... game over.");
}

Console.WriteLine("Druk op een toets om af te sluiten...");
Console.ReadKey(true);