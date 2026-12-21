using System.Collections.ObjectModel;
using System.Windows.Input;
using MOVIE.Models;
using MOVIE.Services;

namespace MOVIE.ViewModels;

public class SearchViewModel : BaseViewModel
{
    private readonly IMovieService _movies;

    public SearchViewModel(IMovieService movies)
    {
        _movies = movies;

        ForYou = new ObservableCollection<Movie>();
        Favorites = new ObservableCollection<Movie>();
        BasedOnInterests = new ObservableCollection<Movie>();
        Results = new ObservableCollection<Movie>();
        Genres = new ObservableCollection<string>
        {
            "Все", "Фантастика", "Драма", "Триллер", "Мелодрама", "Боевик"
        };

        OpenMovieCommand = new Command<Movie>(async movie => await OpenMovieAsync(movie));
        SelectGenreCommand = new Command<string>(SelectGenre);

        LoadDefault();
    }

    public ObservableCollection<Movie> ForYou { get; }
    public ObservableCollection<Movie> Favorites { get; }
    public ObservableCollection<Movie> BasedOnInterests { get; }
    public ObservableCollection<Movie> Results { get; }
    public ObservableCollection<string> Genres { get; }

    private string _query = "";
    public string Query
    {
        get => _query;
        set
        {
            if (SetProperty(ref _query, value))
            {
                OnPropertyChanged(nameof(IsDefaultView));
                OnPropertyChanged(nameof(IsSearchView));
                ApplySearch();
            }
        }
    }

    private string _selectedGenre = "Все";
    public string SelectedGenre
    {
        get => _selectedGenre;
        set
        {
            if (SetProperty(ref _selectedGenre, value))
            {
                OnPropertyChanged(nameof(IsDefaultView));
                OnPropertyChanged(nameof(IsSearchView));
                ApplySearch();
            }
        }
    }

    public bool IsDefaultView => string.IsNullOrWhiteSpace(Query) && SelectedGenre == "Все";
    public bool IsSearchView => !IsDefaultView;

    public ICommand OpenMovieCommand { get; }
    public ICommand SelectGenreCommand { get; }

    private void LoadDefault()
    {
        ForYou.Clear();
        Favorites.Clear();
        BasedOnInterests.Clear();

        var all = _movies.GetAll();
        foreach (var m in all.Take(2)) ForYou.Add(m);
        foreach (var m in all.Skip(1).Take(2)) Favorites.Add(m);
        foreach (var m in all.Reverse().Take(2)) BasedOnInterests.Add(m);
    }

    private void ApplySearch()
    {
        if (IsDefaultView)
        {
            LoadDefault();
            return;
        }

        Results.Clear();
        var found = _movies.Search(Query, SelectedGenre == "Все" ? null : SelectedGenre);
        foreach (var m in found) Results.Add(m);

        OnPropertyChanged(nameof(IsDefaultView));
        OnPropertyChanged(nameof(IsSearchView));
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