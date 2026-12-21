namespace MOVIE.Models;

public class UserMovie
{
    public int UserId { get; set; }
    public int MovieId { get; set; }
    public WatchStatus Status { get; set; }
}