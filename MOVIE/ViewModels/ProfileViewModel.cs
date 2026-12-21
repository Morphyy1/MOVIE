using System.Windows.Input;
using MOVIE.Data;
using MOVIE.Models;
using MOVIE.Services;

namespace MOVIE.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly ISessionService _session;
    private readonly IMovieService _movies;
    private readonly IUserRepository _users;

    public ProfileViewModel(IAuthService auth, ISessionService session, IMovieService movies, IUserRepository users)
    {
        _auth = auth;
        _session = session;
        _movies = movies;
        _users = users;

        LogoutCommand = new Command(OnLogout);
        EditNameCommand = new Command(async () => await EditNameAsync());
        NotificationsCommand = new Command(async () => await ShowNotificationsAsync());
        AboutCommand = new Command(async () => await ShowAboutAsync());
    }

    private string _displayName = "";
    public string DisplayName
    {
        get => _displayName;
        set => SetProperty(ref _displayName, value);
    }

    private string _login = "";
    public string Login
    {
        get => _login;
        set => SetProperty(ref _login, value);
    }

    private int _wantCount;
    public int WantCount
    {
        get => _wantCount;
        set => SetProperty(ref _wantCount, value);
    }

    private int _watchedCount;
    public int WatchedCount
    {
        get => _watchedCount;
        set => SetProperty(ref _watchedCount, value);
    }

    private int _daysInCinema;
    public int DaysInCinema
    {
        get => _daysInCinema;
        set => SetProperty(ref _daysInCinema, value);
    }

    public ICommand LogoutCommand { get; }
    public ICommand EditNameCommand { get; }
    public ICommand NotificationsCommand { get; }
    public ICommand AboutCommand { get; }

    public void Load()
    {
        var userId = _session.CurrentUserId;
        if (userId is null) return;

        var user = _users.FindById(userId.Value);
        if (user is null) return;

        DisplayName = string.IsNullOrWhiteSpace(user.DisplayName) ? user.Login : user.DisplayName;
        Login = "@" + user.Login;
        DaysInCinema = Math.Max(1, (int)(DateTime.Now - user.RegisteredAt).TotalDays + 1);

        WantCount = _movies.GetByStatus(WatchStatus.WantToWatch).Count;
        WatchedCount = _movies.GetByStatus(WatchStatus.Watched).Count;
    }

    private async Task EditNameAsync()
    {
        var userId = _session.CurrentUserId;
        if (userId is null) return;

        var user = _users.FindById(userId.Value);
        if (user is null) return;

        var newName = await Shell.Current.DisplayPromptAsync(
            "Изменить имя",
            "Введите новое имя",
            accept: "Сохранить",
            cancel: "Отмена",
            initialValue: user.DisplayName);

        if (string.IsNullOrWhiteSpace(newName)) return;

        user.DisplayName = newName.Trim();
        _users.Update(user);
        DisplayName = user.DisplayName;
    }

    private async Task ShowNotificationsAsync()
    {
        await Shell.Current.DisplayAlert("Уведомления", "Push-уведомления пока не настроены.", "OK");
    }

    private async Task ShowAboutAsync()
    {
        await Shell.Current.DisplayAlert("О нас", "MOVIE — ваш личный киноархив. Версия 1.0", "OK");
    }

    private void OnLogout()
    {
        _auth.Logout();
        Shell.Current.GoToAsync("//login");
    }
}