using MOVIE.Data;
using MOVIE.Models;

namespace MOVIE.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly ISessionService _session;

    public MovieService(IMovieRepository movies, ISessionService session)
    {
        _movies = movies;
        _session = session;
    }

    public IReadOnlyList<Movie> GetTrending() => _movies.GetAll();

    public IReadOnlyList<Movie> GetForYou() => _movies.GetAll();

    public IReadOnlyList<Movie> Search(string query, string? genre = null)
    {
        var q = (query ?? "").Trim().ToLowerInvariant();
        return _movies.GetAll()
            .Where(m => string.IsNullOrEmpty(q)
                        || m.Title.ToLowerInvariant().Contains(q)
                        || m.OriginalTitle.ToLowerInvariant().Contains(q)
                        || m.Genres.Any(g => g.ToLowerInvariant().Contains(q)))
            .Where(m => genre is null || genre == "Все" || m.Genres.Contains(genre))
            .ToList();
    }

    public Movie? GetDetails(int id) => _movies.GetById(id);

    public IReadOnlyList<Movie> GetByStatus(WatchStatus status)
    {
        var userId = _session.CurrentUserId;
        if (userId is null) return Array.Empty<Movie>();

        var ids = _movies.GetUserMovies(userId.Value)
            .Where(um => um.Status == status)
            .Select(um => um.MovieId)
            .ToHashSet();

        return _movies.GetAll().Where(m => ids.Contains(m.Id)).ToList();
    }

    public void SetStatus(int movieId, WatchStatus status)
    {
        var userId = _session.CurrentUserId;
        if (userId is null) return;
        _movies.SetStatus(userId.Value, movieId, status);
    }

    public void RemoveFromList(int movieId)
    {
        var userId = _session.CurrentUserId;
        if (userId is null) return;
        _movies.RemoveStatus(userId.Value, movieId);
    }
    
    public WatchStatus? GetStatus(int movieId)
    {
        var userId = _session.CurrentUserId;
        if (userId is null) return null;

        var um = _movies.GetUserMovies(userId.Value)
            .FirstOrDefault(x => x.MovieId == movieId);
        return um?.Status;
    }
    
    public IReadOnlyList<Movie> GetAll() => _movies.GetAll();
}