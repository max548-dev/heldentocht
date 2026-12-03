class Monster : Wezen
{
    public string[] Intro { get; set; }
    public Monster(string naam, int maxHp, int verdediging, int schadeDobbelsteen, params string[] intros)
        : base(naam, maxHp, verdediging, schadeDobbelsteen)
    {
        Intro = intros;
    }

    public string WillekeurigeIntro()
    {
        int index = Random.Shared.Next(Intro.Length);
        return Intro[index];
    }
}