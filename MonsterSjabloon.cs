class MonsterSjabloon
{
    public string Naam { get; set; } = "";
    public int MaxHp { get; set; }
    public int Verdediging { get; set; }
    public int SchadeDobbelsteen { get; set; }
    public string[] Intros { get; set; } = [];

    public Monster MaakMonster()
    {
        return new Monster(Naam, MaxHp, Verdediging, SchadeDobbelsteen, Intros);
    }
}