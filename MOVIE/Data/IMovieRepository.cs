using MOVIE.Models;

namespace MOVIE.Data;

public interface IMovieRepository
{
    IReadOnlyList<Movie> GetAll();
    Movie? GetById(int id);
    IReadOnlyList<UserMovie> GetUserMovies(int userId);
    void SetStatus(int userId, int movieId, WatchStatus status);
    void RemoveStatus(int userId, int movieId);
}