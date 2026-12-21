using System.Collections.ObjectModel;
using System.Windows.Input;
using MOVIE.Models;
using MOVIE.Services;

namespace MOVIE.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly IMovieService _movies;

    public HomeViewModel(IMovieService movies)
    {
        _movies = movies;

        Trending = new ObservableCollection<Movie>();
        Genres = new ObservableCollection<string>
        {
            "Все", "Фантастика", "Драма", "Триллер", "Мелодрама", "Боевик"
        };

        OpenMovieCommand = new Command<Movie>(async movie => await OpenMovieAsync(movie));
        SelectGenreCommand = new Command<string>(SelectGenre);
        GoToSearchCommand = new Command(async () => await Shell.Current.GoToAsync("//main/search"));

        Load();
    }

    public ObservableCollection<Movie> Trending { get; }
    public ObservableCollection<string> Genres { get; }

    private string _selectedGenre = "Все";
    public string SelectedGenre
    {
        get => _selectedGenre;
        set
        {
            if (SetProperty(ref _selectedGenre, value))
                Load();
        }
    }

    private string _greeting = "Добрый вечер";
    public string Greeting
    {
        get => _greeting;
        set => SetProperty(ref _greeting, value);
    }

    public ICommand OpenMovieCommand { get; }
    public ICommand SelectGenreCommand { get; }
    public ICommand GoToSearchCommand { get; }

    private void Load()
    {
        Trending.Clear();
        var list = SelectedGenre == "Все"
            ? _movies.GetTrending()
            : _movies.Search("", SelectedGenre);
        foreach (var m in list) Trending.Add(m);
    }

    private void SelectGenre(string? genre)
    {
        if (string.IsNullOrEmpty(genre)) return;
        SelectedGenre = genre;
    }

    private async Task OpenMovieAsync(Movie? movie)
    {
        if (movie is null) return;
        await Shell.Current.GoToAsync($"moviedetails?id={movie.Id}");
    }
}