using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Turtlebot_Frontend;

public record Robot(int Id, string Name, string Modell);

public record MapSession(
    int Id,
    [property: JsonPropertyName("robot_id")] int RobotId,
    DateOnly Startzeit,
    DateOnly Endzeit,
    string Status)
{
    public string Title => $"Session {Id}";
    public string Subtitle => $"{Startzeit:dd.MM.yyyy}, {Status}";
}

public record RobotMap(
    int Id,
    [property: JsonPropertyName("mapsession_id")] int MapSessionId,
    string Name,
    string Methode,
    int Width,
    int Height,
    string Ursprung,
    string Karte,
    double Resolution)
{
    // One signed byte per cell (-1 = unknown, 0..100 = occupancy).
    // The backend sends URL-safe base64 ("-" and "_"), C# expects "+" and "/"
    public sbyte[] DecodeCells()
    {
        var text = Karte.Replace('-', '+').Replace('_', '/');
        text = text.PadRight(text.Length + (4 - text.Length % 4) % 4, '=');
        return Array.ConvertAll(Convert.FromBase64String(text), b => unchecked((sbyte)b));
    }
}

public class Api
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http = new();

    public Api()
    {
        var url = Environment.GetEnvironmentVariable("TURTLE_URL") ?? "http://127.0.0.1:8000";
        var key = Environment.GetEnvironmentVariable("TURTLE_KEY")
                  ?? throw new InvalidOperationException("Set the environment variable TURTLE_KEY.");

        _http.BaseAddress = new Uri(url);
        _http.DefaultRequestHeaders.Add("X-API-Key", key);
    }

    public Task<List<Robot>> GetRobots() => Get<Robot>("/robots/");
    public Task<List<MapSession>> GetSessions() => Get<MapSession>("/mapsession/");
    public Task<List<RobotMap>> GetMaps() => Get<RobotMap>("/maps/");

    private async Task<List<T>> Get<T>(string path) =>
        await _http.GetFromJsonAsync<List<T>>(path, Json) ?? new List<T>();
}