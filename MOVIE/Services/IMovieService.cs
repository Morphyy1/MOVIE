using MOVIE.Models;

namespace MOVIE.Services;

public interface IMovieService
{
    IReadOnlyList<Movie> GetTrending();
    IReadOnlyList<Movie> GetForYou();
    IReadOnlyList<Movie> Search(string query, string? genre = null);
    Movie? GetDetails(int id);
    IReadOnlyList<Movie> GetByStatus(WatchStatus status);
    void SetStatus(int movieId, WatchStatus status);
    void RemoveFromList(int movieId);
    WatchStatus? GetStatus(int movieId);
    IReadOnlyList<Movie> GetAll();
}