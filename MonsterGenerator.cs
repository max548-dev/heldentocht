static class MonsterGenerator
{
    public static Monster Willekeurig()
    {
        int keuze = Dobbelsteen.Gooi(12);

        switch (keuze)
        {
            case 1:
                return new Monster("Goblin", 12, 10, 6);
            case 2:
                return new Monster("Skelet", 14, 11, 6);
            case 3:
                return new Monster("Ork", 18, 12, 8);
            case 4:
                return new Monster("Reuzenspin", 10, 13, 4);
            case 5:
                return new Monster("Reuzenrat", 6, 8, 4);
            case 6:
                return new Monster("Kobold", 8, 9, 6);
            case 7:
                return new Monster("Wolf", 11, 11, 6);
            case 8:
                return new Monster("Bandiet", 12, 11, 6);
            case 9:
                return new Monster("Slijmkubus", 16, 6, 4);
            case 10:
                return new Monster("Zombie", 18, 7, 6);
            case 11:
                return new Monster("Vleermuis", 5, 13, 4);
            default:
                return new Monster("Gnoll", 13, 10, 6);
        }
    }
}