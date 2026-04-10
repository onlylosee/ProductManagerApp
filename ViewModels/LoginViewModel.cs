using ProductManagerApp.Services;
using ReactiveUI;
using System;
using System.Reactive;
using System.Threading.Tasks;

namespace ProductManagerApp.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading;
    private bool _isPasswordVisible;
    private readonly MainWindowViewModel _mainWindowViewModel;
    private readonly DatabaseService _dbService;

    public LoginViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _dbService = new DatabaseService();

        var canLogin = this.WhenAnyValue(
            x => x.Login,
            x => x.Password,
            x => x.IsLoading,
            (login, password, isLoading) =>
                !string.IsNullOrWhiteSpace(login) &&
                !string.IsNullOrWhiteSpace(password) &&
                !isLoading
        );

        LoginCommand = ReactiveCommand.CreateFromTask(ExecuteLoginAsync, canLogin);
        TogglePasswordCommand = ReactiveCommand.Create(() =>
        {
            IsPasswordVisible = !IsPasswordVisible;
        });
        GoToRegisterCommand = ReactiveCommand.Create(() =>
        {
            _mainWindowViewModel.ShowRegister();
        });
    }

    public string Login
    {
        get => _login;
        set => this.RaiseAndSetIfChanged(ref _login, value);
    }

    public string Password
    {
        get => _password;
        set => this.RaiseAndSetIfChanged(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    public bool IsPasswordVisible
    {
        get => _isPasswordVisible;
        set
        {
            this.RaiseAndSetIfChanged(ref _isPasswordVisible, value);
            this.RaisePropertyChanged(nameof(PasswordChar));
        }
    }

    // Символ для скрытого/открытого пароля
    public char PasswordChar => IsPasswordVisible ? '\0' : '*';

    public string LoginButtonText => IsLoading ? "Загрузка..." : "Войти";

    public ReactiveCommand<Unit, Unit> LoginCommand { get; }
    public ReactiveCommand<Unit, Unit> TogglePasswordCommand { get; }
    public ReactiveCommand<Unit, Unit> GoToRegisterCommand { get; }

    private async Task ExecuteLoginAsync()
    {
        ErrorMessage = string.Empty;
        IsLoading = true;

        try
        {
            var user = await _dbService.AuthenticateUserAsync(Login, Password);
            if (user != null)
            {
                _mainWindowViewModel.LoginSuccessful(user);
            }
            else
            {
                ErrorMessage = "Неверный логин или пароль.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка подключения: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
