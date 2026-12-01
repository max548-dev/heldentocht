class Monster
{
    public string Naam { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Verdediging { get; set; }
    public int SchadeDobbelsteen { get; set; }

    public Monster(string naam, int maxHp, int verdediging, int schadeDobbelsteen)
    {
        Naam = naam;
        MaxHp = maxHp;
        Hp = maxHp;
        Verdediging = verdediging;
        SchadeDobbelsteen = schadeDobbelsteen;
    }

    public bool IsLevend()
    {
        return Hp > 0;
    }

    public void KrijgSchade(int schade)
    {
        Hp -= schade;
        if (Hp < 0) Hp = 0;

        Verteller.Zeg($"{Naam} krijgt {schade} schade! ({Hp}/{MaxHp} HP)");
    }
}