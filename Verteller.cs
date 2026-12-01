static class Verteller
{
    public static void Zeg(string tekst, int wachtMS = 700)
    {
        Console.WriteLine(tekst);
        Thread.Sleep(wachtMS);
    }
}