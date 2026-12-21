using System.Windows.Input;
using MOVIE.Services;

namespace MOVIE.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService _auth;

    public RegisterViewModel(IAuthService auth)
    {
        _auth = auth;
        RegisterCommand = new Command(async () => await OnRegisterAsync(), () => !IsBusy);
        GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//login"));
    }

    private string _login = "";
    public string Login
    {
        get => _login;
        set => SetProperty(ref _login, value);
    }

    private string _password = "";
    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    private string _confirm = "";
    public string Confirm
    {
        get => _confirm;
        set => SetProperty(ref _confirm, value);
    }

    private string? _error;
    public string? Error
    {
        get => _error;
        set
        {
            if (SetProperty(ref _error, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(Error);

    public ICommand RegisterCommand { get; }
    public ICommand GoToLoginCommand { get; }

    private async Task OnRegisterAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        Error = null;

        try
        {
            var (user, error) = _auth.Register(Login, Password, Confirm);
            if (user is null)
            {
                Error = error ?? "Ошибка регистрации";
                return;
            }

            await Shell.Current.GoToAsync("//main/home");
        }
        finally
        {
            IsBusy = false;
            (RegisterCommand as Command)?.ChangeCanExecute();
        }
    }
}