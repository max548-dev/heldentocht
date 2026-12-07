using System.Text.Json;

static class MonsterGenerator
{
    private static readonly MonsterBestand bestand = laad();

    private static MonsterBestand laad()
    {
        string pad = Path.Combine(AppContext.BaseDirectory, "monsters.json");
        string json = File.ReadAllText(pad);

        var opties = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<MonsterBestand>(json, opties)!;
    }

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