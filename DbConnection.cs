using System.Text.Json;

namespace LINQtest;

public static class DbConnection
{
    public static string GetConnection(string name)
    {
        string json = File.ReadAllText("connections.json");

        Dictionary<string, string> connections =
            JsonSerializer.Deserialize<Dictionary<string, string>>(json)!;

        return connections[name];
    }
}