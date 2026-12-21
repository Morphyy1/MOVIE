using MOVIE.Models;

namespace MOVIE.Data;

public static class MockData
{
    public static List<Movie> Movies { get; } = new()
    {
        new Movie
        {
            Id = 1,
            Title = "Дюна: Часть вторая",
            OriginalTitle = "Dune: Part Two",
            PosterUrl = "https://image.tmdb.org/t/p/w500/1pdfLvkbY9ohJlCjQH2CZjjYVvJ.jpg",
            BackdropUrl = "https://image.tmdb.org/t/p/w780/xOMo8BRK7PfcJv9JCnx7s5hj0PX.jpg",
            Year = 2024,
            Duration = "2 ч 46 мин",
            Rating = 8.5,
            RatingsCount = 12400,
            Genres = new() { "Фантастика", "Боевик", "Драма" },
            Description = "Пол Атрейдес объединяется с Чани и фрименами, чтобы отомстить заговорщикам, уничтожившим его семью.",
            WatchUrl = "https://www.youtube.com/results?search_query=Dune+Part+Two"
        },
        new Movie
        {
            Id = 2,
            Title = "Анатомия падения",
            OriginalTitle = "Anatomy of a Fall",
            PosterUrl = "https://image.tmdb.org/t/p/w500/kQs6keheMwCxJxrzV83VUwFtHkB.jpg",
            BackdropUrl = "https://image.tmdb.org/t/p/w780/7b5fZ1xZ8t4pQe2o6W1r8yJk9mN.jpg",
            Year = 2023,
            Duration = "2 ч 31 мин",
            Rating = 7.7,
            RatingsCount = 9800,
            Genres = new() { "Драма", "Триллер" },
            Description = "Женщина оказывается под подозрением в убийстве мужа; единственный свидетель — их слепой сын.",
            WatchUrl = "https://www.youtube.com/results?search_query=Anatomy+of+a+Fall"
        },
        new Movie
        {
            Id = 3,
            Title = "Прошлые жизни",
            OriginalTitle = "Past Lives",
            PosterUrl = "https://image.tmdb.org/t/p/w500/k3waqVXSnvCZWfJYNtdamTusy6o.jpg",
            BackdropUrl = "https://image.tmdb.org/t/p/w780/3fZ1xZ8t4pQe2o6W1r8yJk9mN.jpg",
            Year = 2023,
            Duration = "1 ч 45 мин",
            Rating = 7.8,
            RatingsCount = 5400,
            Genres = new() { "Мелодрама", "Драма" },
            Description = "Два друга детства встречаются через двадцать лет и размышляют о судьбе, любви и выборе.",
            WatchUrl = "https://www.youtube.com/results?search_query=Past+Lives"
        }
    };

    public static User DemoUser { get; } = new()
    {
        Id = 1,
        Login = "demo",
        Password = "demo123",
        DisplayName = "Лавринович Станислав",
        AvatarUrl = "",
        RegisteredAt = DateTime.Now.AddDays(-5)
    };

    public static List<UserMovie> UserMovies { get; } = new()
    {
        new UserMovie { UserId = 1, MovieId = 1, Status = WatchStatus.WantToWatch },
        new UserMovie { UserId = 1, MovieId = 2, Status = WatchStatus.Watched },
        new UserMovie { UserId = 1, MovieId = 3, Status = WatchStatus.WantToWatch }
    };
}