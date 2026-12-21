namespace MOVIE.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string OriginalTitle { get; set; } = "";
    public string PosterUrl { get; set; } = "";
    public string BackdropUrl { get; set; } = "";
    public int Year { get; set; }
    public string Duration { get; set; } = "";
    public double Rating { get; set; }
    public int RatingsCount { get; set; }
    public List<string> Genres { get; set; } = new();
    public string Description { get; set; } = "";
    public string WatchUrl { get; set; } = "";
    
    public string Meta => $"{Year} · {Duration}";
}