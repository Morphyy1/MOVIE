namespace MOVIE.Services;

public interface ISessionService
{
    int? CurrentUserId { get; }
    bool IsAuthenticated { get; }
    void SetUser(int userId);
    void Clear();
}