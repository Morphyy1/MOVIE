using MOVIE.Models;

namespace MOVIE.Data;

public class InMemoryMovieRepository : IMovieRepository
{
    private readonly List<Movie> _movies = MockData.Movies.ToList();
    private readonly List<UserMovie> _userMovies = MockData.UserMovies.ToList();

    public IReadOnlyList<Movie> GetAll() => _movies;

    public Movie? GetById(int id) => _movies.FirstOrDefault(m => m.Id == id);

    public IReadOnlyList<UserMovie> GetUserMovies(int userId) =>
        _userMovies.Where(um => um.UserId == userId).ToList();

    public void SetStatus(int userId, int movieId, WatchStatus status)
    {
        var existing = _userMovies.FirstOrDefault(um => um.UserId == userId && um.MovieId == movieId);
        if (existing is null)
        {
            _userMovies.Add(new UserMovie { UserId = userId, MovieId = movieId, Status = status });
        }
        else
        {
            existing.Status = status;
        }
    }

    public void RemoveStatus(int userId, int movieId)
    {
        _userMovies.RemoveAll(um => um.UserId == userId && um.MovieId == movieId);
    }
}