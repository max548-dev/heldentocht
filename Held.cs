class Held : Wezen
{
    public int Drankjes {get; set; } = 2;
    public Held(string naam, int maxHp, int verdediging, int schadeDobbelsteen)
        : base(naam, maxHp, verdediging, schadeDobbelsteen)
    {
    }

    public bool DrinkDrankje()
    {
        if (Drankjes == 0)
        {
            Console.WriteLine("Je hebt geen drankjes meer!");
            return false;
        }

        Drankjes--;
        Verteller.Zeg($"{Naam} drinkt een healing potion...", 1000);
        Genees(Dobbelsteen.Gooi(4) + Dobbelsteen.Gooi(4) + 2);
        return true;
    }
}