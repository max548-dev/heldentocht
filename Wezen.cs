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

    public void ValAan(Wezen doel)
    {
        Verteller.Zeg($"{Naam} gooit de d20...", 1000);
        int worp = Dobbelsteen.Gooi(20);

        if (worp == 1)
        {
            Verteller.Zeg("...1! Kritieke misser!");
            Verteller.Zeg($"{Naam} struikelt en slaat volledig mis.");
        }
        else if (worp == 20)
        {
            Verteller.Zeg("...20! KRITIEKE TREFFER!");
            int schade = Dobbelsteen.Gooi(SchadeDobbelsteen) + Dobbelsteen.Gooi(SchadeDobbelsteen);
            doel.KrijgSchade(schade);
        }
        else if (worp >= doel.Verdediging)
        {
            Verteller.Zeg($"...{worp}! Raak!");
            doel.KrijgSchade(Dobbelsteen.Gooi(SchadeDobbelsteen));
        }
        else
        {
            Verteller.Zeg($"...{worp}. Mis!");
        }
    }

    public void Genees(int hoeveel)
    {
        int oudeHp = Hp;

        Hp += hoeveel;
        if (Hp > MaxHp) Hp = MaxHp;

        int hersteld = Hp - oudeHp;
        Verteller.Zeg($"{Naam} herstelt {hersteld} HP. ({Hp}/{MaxHp} HP)");
    }
}