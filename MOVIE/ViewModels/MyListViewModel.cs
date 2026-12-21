using System.Collections.ObjectModel;
using System.Windows.Input;
using MOVIE.Models;
using MOVIE.Services;

namespace MOVIE.ViewModels;

public class MyListViewModel : BaseViewModel
{
    private readonly IMovieService _movies;

    public MyListViewModel(IMovieService movies)
    {
        _movies = movies;

        WantToWatch = new ObservableCollection<Movie>();
        Watched = new ObservableCollection<Movie>();

        ShowWantCommand = new Command(() => SelectTab(WatchStatus.WantToWatch));
        ShowWatchedCommand = new Command(() => SelectTab(WatchStatus.Watched));
        OpenMovieCommand = new Command<Movie>(async movie => await OpenMovieAsync(movie));
    }

    public ObservableCollection<Movie> WantToWatch { get; }
    public ObservableCollection<Movie> Watched { get; }

    private bool _isWantSelected = true;
    public bool IsWantSelected
    {
        get => _isWantSelected;
        set
        {
            if (SetProperty(ref _isWantSelected, value))
            {
                OnPropertyChanged(nameof(IsWatchedSelected));
                OnPropertyChanged(nameof(CurrentMovies));
            }
        }
    }

    public bool IsWatchedSelected => !IsWantSelected;

    public ObservableCollection<Movie> CurrentMovies => IsWantSelected ? WantToWatch : Watched;

    public ICommand ShowWantCommand { get; }
    public ICommand ShowWatchedCommand { get; }
    public ICommand OpenMovieCommand { get; }

    public void Load()
    {
        WantToWatch.Clear();
        Watched.Clear();

        foreach (var m in _movies.GetByStatus(WatchStatus.WantToWatch))
            WantToWatch.Add(m);

        foreach (var m in _movies.GetByStatus(WatchStatus.Watched))
            Watched.Add(m);

        OnPropertyChanged(nameof(CurrentMovies));
    }

    private void SelectTab(WatchStatus status)
    {
        IsWantSelected = status == WatchStatus.WantToWatch;
    }

    private async Task OpenMovieAsync(Movie? movie)
    {
        if (movie is null) return;
        await Shell.Current.GoToAsync($"moviedetails?id={movie.Id}");
    }
}