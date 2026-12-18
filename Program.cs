using System.Net;
using System.Text.Json;

try
{
    string json = File.ReadAllText("appsettings.json");
    var settings = JsonSerializer.Deserialize<Settings>(json);
    string? key = settings?.Tmdb?.ApiKey;

    if (string.IsNullOrWhiteSpace(key))
    {
        Console.WriteLine("Enter your TMDB API key in appsettings.json.");
        return;
    }

    Console.Write("Enter a movie title: ");
    string? title = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(title))
    {
        Console.WriteLine("The title cannot be empty");
        return;
    }

    using HttpClient client = new HttpClient();
    client.Timeout = TimeSpan.FromSeconds(15);
    Movie? movie = await TmdbClient.FindMovie(client, title.Trim(), key.Trim());

    if (movie == null)
    {
        Console.WriteLine("Movie not found");
        return;
    }

    Console.WriteLine($"Title: {movie.title}");
    Console.WriteLine($"Release date: {movie.release_date}");
    Console.WriteLine($"Rating: {movie.vote_average:F1}/10");
    Console.WriteLine($"Overview: {movie.overview}");
}
catch (IOException)
{
    Console.WriteLine("Cannot read appsettings.json");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Access to appsettings.json denied");
}
catch (HttpRequestException ex)
{
    if (ex.StatusCode == HttpStatusCode.Unauthorized || ex.StatusCode == HttpStatusCode.Forbidden)
        Console.WriteLine("Check your TMDB API key");
    else if (ex.StatusCode == null)
        Console.WriteLine("Cannot connect to TMDB Check internet connection");
    else
        Console.WriteLine($"TMDB request failed HTTP error: {(int)ex.StatusCode}");
}
catch (TaskCanceledException)
{
    Console.WriteLine("The request timed out");
}
catch (JsonException)
{
    Console.WriteLine("Invalid JSON in appsettings json or TMDB response");
}

class Settings
{
    public TmdbSettings? Tmdb { get; set; }
}

class TmdbSettings
{
    public string? ApiKey { get; set; }
}
