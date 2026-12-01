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

    // Held valt aan
    Verteller.Zeg($"{held.Naam} gooit de d20...", 1000);
    int worp = Dobbelsteen.Gooi(20);

    if (worp >= monster.Verdediging)
    {
        Verteller.Zeg($"...{worp}! Raak!");
        monster.KrijgSchade(Dobbelsteen.Gooi(held.SchadeDobbelsteen));
    }
    else
    {
        Verteller.Zeg($"...{worp}. Mis!");
    }

    if (!monster.IsLevend()) break;

    // Monster valt aan
    Verteller.Zeg($"{monster.Naam} gooit de d20...", 1000);
    worp = Dobbelsteen.Gooi(20);

    if (worp >= held.Verdediging)
    {
        Verteller.Zeg($"...{worp}! Raak!");
        held.KrijgSchade(Dobbelsteen.Gooi(monster.SchadeDobbelsteen));
    }
    else
    {
        Verteller.Zeg($"...{worp}. Mis!");
    }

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