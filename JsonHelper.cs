using System.IO;
using System.Text.Json;

public static class JsonHelper
{
    public static T? LoadFromFile<T>(string filePath)
    {
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<T>(json);
    }
}