static class MonsterGenerator
{
    private static readonly MonsterBestand bestand = DataLader.Laad<MonsterBestand>("monsters.json");

    public static Monster Willekeurig()
    {
        int index = Random.Shared.Next(bestand.Monsters.Count);
        return bestand.Monsters[index].MaakMonster();
    }

    public static Monster Eindbaas()
    {
        return bestand.Eindbaas.MaakMonster();
    }
}