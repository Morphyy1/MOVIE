using System.Windows.Input;
using MOVIE.Models;
using MOVIE.Services;

namespace MOVIE.ViewModels;

public class MovieDetailsViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IMovieService _movies;

    public MovieDetailsViewModel(IMovieService movies, ISessionService session)
    {
        _movies = movies;

        WatchCommand = new Command(async () => await OpenWatchAsync());
        WantCommand = new Command(() => SetStatus(WatchStatus.WantToWatch));
        WatchedCommand = new Command(() => SetStatus(WatchStatus.Watched));
        RemoveCommand = new Command(RemoveFromList);
    }

    private Movie? _movie;
    public Movie? Movie
    {
        get => _movie;
        set
        {
            if (SetProperty(ref _movie, value))
            {
                OnPropertyChanged(nameof(HasMovie));
                OnPropertyChanged(nameof(GenresText));
            }
        }
    }

    public bool HasMovie => Movie is not null;
    public string GenresText => Movie is null ? "" : string.Join(" · ", Movie.Genres);

    private WatchStatus? _currentStatus;
    public WatchStatus? CurrentStatus
    {
        get => _currentStatus;
        set
        {
            if (SetProperty(ref _currentStatus, value))
            {
                OnPropertyChanged(nameof(IsWant));
                OnPropertyChanged(nameof(IsWatched));
                OnPropertyChanged(nameof(StatusText));
            }
        }
    }

    public bool IsWant => CurrentStatus == WatchStatus.WantToWatch;
    public bool IsWatched => CurrentStatus == WatchStatus.Watched;
    public string StatusText => CurrentStatus switch
    {
        WatchStatus.WantToWatch => "В списке «Хочу посмотреть»",
        WatchStatus.Watched => "Отмечено как просмотренное",
        _ => "Не в списке"
    };

    public ICommand WatchCommand { get; }
    public ICommand WantCommand { get; }
    public ICommand WatchedCommand { get; }
    public ICommand RemoveCommand { get; }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var raw) && int.TryParse(raw?.ToString(), out var id))
        {
            Movie = _movies.GetDetails(id);
            RefreshStatus();
        }
    }

    private void RefreshStatus()
    {
        if (Movie is null)
        {
            CurrentStatus = null;
            return;
        }
        CurrentStatus = _movies.GetStatus(Movie.Id);
    }

    private void SetStatus(WatchStatus status)
    {
        if (Movie is null) return;
        _movies.SetStatus(Movie.Id, status);
        CurrentStatus = status;
    }

    private void RemoveFromList()
    {
        if (Movie is null) return;
        _movies.RemoveFromList(Movie.Id);
        CurrentStatus = null;
    }

    private async Task OpenWatchAsync()
    {
        if (Movie is null || string.IsNullOrWhiteSpace(Movie.WatchUrl)) return;
        await Launcher.OpenAsync(Movie.WatchUrl);
    }
}