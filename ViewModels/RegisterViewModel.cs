using ProductManagerApp.Services;
using ReactiveUI;
using System;
using System.Reactive;
using System.Threading.Tasks;

namespace ProductManagerApp.ViewModels;

public class RegisterViewModel : ViewModelBase
{
    private string _fullName = string.Empty;
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;
    private bool _isLoading;
    private bool _isPasswordVisible;
    private int _selectedRoleIndex;
    private readonly MainWindowViewModel _mainWindowViewModel;
    private readonly DatabaseService _dbService;

    public RegisterViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _dbService = new DatabaseService();

        var canRegister = this.WhenAnyValue(
            x => x.FullName,
            x => x.Login,
            x => x.Password,
            x => x.IsLoading,
            (fullName, login, password, isLoading) =>
                !string.IsNullOrWhiteSpace(fullName) &&
                !string.IsNullOrWhiteSpace(login) &&
                !string.IsNullOrWhiteSpace(password) &&
                !isLoading
        );

        RegisterCommand = ReactiveCommand.CreateFromTask(ExecuteRegisterAsync, canRegister);
        GoToLoginCommand = ReactiveCommand.Create(() =>
        {
            _mainWindowViewModel.Logout();
        });
        TogglePasswordCommand = ReactiveCommand.Create(() =>
        {
            IsPasswordVisible = !IsPasswordVisible;
        });
    }

    public string FullName
    {
        get => _fullName;
        set => this.RaiseAndSetIfChanged(ref _fullName, value);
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

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => this.RaiseAndSetIfChanged(ref _confirmPassword, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
    }

    public string SuccessMessage
    {
        get => _successMessage;
        set => this.RaiseAndSetIfChanged(ref _successMessage, value);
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

    public int SelectedRoleIndex
    {
        get => _selectedRoleIndex;
        set => this.RaiseAndSetIfChanged(ref _selectedRoleIndex, value);
    }

    public string[] Roles => new[] { "Авторизированный клиент", "Менеджер", "Администратор" };

    public char PasswordChar => IsPasswordVisible ? '\0' : '*';

    public ReactiveCommand<Unit, Unit> RegisterCommand { get; }
    public ReactiveCommand<Unit, Unit> GoToLoginCommand { get; }
    public ReactiveCommand<Unit, Unit> TogglePasswordCommand { get; }

    private async Task ExecuteRegisterAsync()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают.";
            return;
        }

        if (Password.Length < 3)
        {
            ErrorMessage = "Пароль должен содержать минимум 3 символа.";
            return;
        }

        IsLoading = true;

        try
        {
            var role = Roles[SelectedRoleIndex];
            var result = await _dbService.RegisterUserAsync(role, FullName, Login, Password);

            if (result == "ok")
            {
                SuccessMessage = "Регистрация успешна! Теперь войдите.";
                ErrorMessage = string.Empty;
            }
            else if (result == "exists")
            {
                ErrorMessage = "Пользователь с таким логином уже существует.";
            }
            else
            {
                ErrorMessage = result; // Реальная ошибка БД
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
