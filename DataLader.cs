using System.Text.Json;

static class DataLader
{
    private static readonly JsonSerializerOptions opties = new() { PropertyNameCaseInsensitive = true };

    public static T Laad<T>(string bestandsnaam)
    {
        string pad = Path.Combine(AppContext.BaseDirectory, bestandsnaam);
        string json = File.ReadAllText(pad);
        return JsonSerializer.Deserialize<T>(json, opties)!;
    }
}