using ProductManagerApp.Entities;
using ReactiveUI;

namespace ProductManagerApp.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;

    public MainWindowViewModel()
    {
        _contentViewModel = new LoginViewModel(this);
    }

    public ViewModelBase ContentViewModel
    {
        get => _contentViewModel;
        private set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
    }

    public void LoginSuccessful(User user)
    {
        ContentViewModel = new ProductListViewModel(user, this);
    }

    public void ShowRegister()
    {
        ContentViewModel = new RegisterViewModel(this);
    }

    public void Logout()
    {
        ContentViewModel = new LoginViewModel(this);
    }
}
