using ProductManagerApp.Entities;
using ProductManagerApp.Services;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Threading.Tasks;

namespace ProductManagerApp.ViewModels;

public class ProductListViewModel : ViewModelBase
{
    private readonly User _currentUser;
    private readonly MainWindowViewModel _mainWindowViewModel;
    private readonly DatabaseService _dbService;
    private string _searchFilter = string.Empty;
    private string _selectedSort = "NAME_ASC";
    private ObservableCollection<Product> _products = new();
    private int _selectedSortIndex;
    private bool _isLoading;
    private Product? _selectedProduct;

    public ProductListViewModel(User user, MainWindowViewModel mainWindowViewModel)
    {
        _currentUser = user;
        _mainWindowViewModel = mainWindowViewModel;
        _dbService = new DatabaseService();
        _selectedSortIndex = 0;

        LogoutCommand = ReactiveCommand.Create(() =>
        {
            _mainWindowViewModel.Logout();
        });

        DeleteProductCommand = ReactiveCommand.CreateFromTask<string>(ExecuteDeleteProductAsync);

        _ = LoadProductsAsync();

        this.WhenAnyValue(x => x.SearchFilter)
            .Subscribe(async _ => await UpdateProductsAsync());
        this.WhenAnyValue(x => x.SelectedSort)
            .Subscribe(async _ => await UpdateProductsAsync());
    }

    public ObservableCollection<Product> Products
    {
        get => _products;
        private set => this.RaiseAndSetIfChanged(ref _products, value);
    }

    public string SearchFilter
    {
        get => _searchFilter;
        set => this.RaiseAndSetIfChanged(ref _searchFilter, value);
    }

    public string SelectedSort
    {
        get => _selectedSort;
        set => this.RaiseAndSetIfChanged(ref _selectedSort, value);
    }

    public int SelectedSortIndex
    {
        get => _selectedSortIndex;
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedSortIndex, value);
            SelectedSort = value switch
            {
                0 => "NAME_ASC",
                1 => "NAME_DESC",
                2 => "PRICE_ASC",
                3 => "PRICE_DESC",
                4 => "STOCK_ASC",
                5 => "STOCK_DESC",
                _ => "NAME_ASC"
            };
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => this.RaiseAndSetIfChanged(ref _isLoading, value);
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => this.RaiseAndSetIfChanged(ref _selectedProduct, value);
    }

    public string[] SortDisplayNames => new[]
    {
        "По имени (А-Я)", "По имени (Я-А)",
        "По цене (возр.)", "По цене (убыв.)",
        "По остатку (возр.)", "По остатку (убыв.)"
    };

    public bool IsAdmin => _currentUser.Role == "Администратор";
    public string WelcomeText => $"Добро пожаловать, {_currentUser.FullName} ({_currentUser.Role})";

    public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
    public ReactiveCommand<string, Unit> DeleteProductCommand { get; }

    private async Task LoadProductsAsync()
    {
        IsLoading = true;
        try
        {
            Products = await _dbService.GetProductsAsync("", SelectedSort);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки товаров: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task UpdateProductsAsync()
    {
        if (IsAdmin)
        {
            Products = await _dbService.GetProductsAsync(SearchFilter, SelectedSort);
        }
        else
        {
            Products = await _dbService.GetProductsAsync("", "NAME_ASC");
        }
    }

    private async Task ExecuteDeleteProductAsync(string productArticle)
    {
        if (!IsAdmin) return;

        var result = await _dbService.DeleteProductAsync(productArticle);
        if (result)
        {
            await UpdateProductsAsync();
        }
    }
}
