namespace MOVIE.Services;

public class SessionService : ISessionService
{
    private const string Key = "current_user_id";

    public int? CurrentUserId
    {
        get
        {
            var raw = Preferences.Default.Get(Key, string.Empty);
            return int.TryParse(raw, out var id) ? id : null;
        }
    }

    public bool IsAuthenticated => CurrentUserId.HasValue;

    public void SetUser(int userId) => Preferences.Default.Set(Key, userId.ToString());

    public void Clear() => Preferences.Default.Remove(Key);
}