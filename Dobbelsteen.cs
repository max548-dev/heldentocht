static class Dobbelsteen
{
    public static int Gooi(int zijden)
    {
        return Random.Shared.Next(1, zijden + 1);
    }
}