using System.Text.Json;

public class TmdbClient
{
    public static async Task<Movie?> FindMovie(HttpClient client, string title, string key)
    {
        string url = "https://api.themoviedb.org/3/search/movie";
        url += "?api_key=" + Uri.EscapeDataString(key);
        url += "&language=en-US&query=" + Uri.EscapeDataString(title);

        string json = await client.GetStringAsync(url);
        var data = JsonSerializer.Deserialize<SearchResult>(json);

        if (data == null || data.results == null)
            throw new JsonException();

        if (data.results.Count == 0)
            return null;

        return data.results[0];
    }
}

public class SearchResult
{
    public List<Movie>? results { get; set; }
}

public class Movie
{
    public string? title { get; set; }
    public string? release_date { get; set; }
    public double vote_average { get; set; }
    public string? overview { get; set; }
}
