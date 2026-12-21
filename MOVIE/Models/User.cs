namespace MOVIE.Models;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";   // пока plain, потом BCrypt
    public string DisplayName { get; set; } = "";
    public string AvatarUrl { get; set; } = "";
    public DateTime RegisteredAt { get; set; }
}