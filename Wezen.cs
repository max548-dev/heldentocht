class Wezen
{
    public string Naam { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Verdediging { get; set; }
    public int SchadeDobbelsteen { get; set; }

    public Wezen(string naam, int maxHP, int verdediging, int schadeDobbelsteen)
    {
        Naam = naam;
        MaxHp = maxHP;
        Hp = maxHP;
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