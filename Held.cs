class Held
{
    public string Naam {get; set; }
    public int Hp {get; set; }
    public int MaxHp {get; set; }
    public int Verdediging {get; set; }

    public Held(string naam, int maxHp, int verdediging)
    {
        Naam = naam;
        MaxHp = maxHp;
        Hp = maxHp;
        Verdediging = verdediging;
    }

    public bool IsLevend()
    {
        return Hp > 0;
    }

    public void KrijgSchade(int schade)
    {
        Hp -= schade;
        if (Hp <0) Hp = 0;

        Console.WriteLine($"{Naam} krijgt {schade} schade! ({Hp}/{MaxHp} HP)");
    }
}