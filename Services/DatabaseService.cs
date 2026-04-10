using Microsoft.EntityFrameworkCore;
using ProductManagerApp.Entities;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ProductManagerApp.Services;

public class DatabaseService : IDisposable
{
    private readonly AppDbContext _context;
    private static readonly object _dbLock = new();

    public DatabaseService()
    {
        _context = new AppDbContext();
    }

    public async Task<User?> AuthenticateUserAsync(string login, string password)
    {
        try
        {
            User? user;
            lock (_dbLock)
            {
                user = _context.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.Login == login && u.Password == password);
            }
            return user;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка аутентификации: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Возвращает: "ok" при успехе, "exists" если логин занят, или текст ошибки.
    /// </summary>
    public async Task<string> RegisterUserAsync(string role, string fullName, string login, string password)
    {
        try
        {
            lock (_dbLock)
            {
                var exists = _context.Users.AsNoTracking().Any(u => u.Login == login);
                if (exists) return "exists";

                var user = new User
                {
                    Role = role,
                    FullName = fullName,
                    Login = login,
                    Password = password
                };
                _context.Users.Add(user);
                _context.SaveChanges();
            }
            return "ok";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка регистрации: {ex.Message}");
            return $"Ошибка БД: {ex.Message}";
        }
    }

    public async Task<ObservableCollection<Product>> GetProductsAsync(string filter = "", string sortBy = "NAME_ASC")
    {
        try
        {
            lock (_dbLock)
            {
                IQueryable<Product> query = _context.Products.AsNoTracking();

                if (!string.IsNullOrWhiteSpace(filter))
                {
                    query = query.Where(p =>
                        p.ProductName.Contains(filter) ||
                        p.ProductArticle.Contains(filter) ||
                        p.Supplier.Contains(filter));
                }

                query = sortBy switch
                {
                    "NAME_DESC" => query.OrderByDescending(p => p.ProductName),
                    "PRICE_ASC" => query.OrderBy(p => p.Price),
                    "PRICE_DESC" => query.OrderByDescending(p => p.Price),
                    "STOCK_ASC" => query.OrderBy(p => p.StockQuantity),
                    "STOCK_DESC" => query.OrderByDescending(p => p.StockQuantity),
                    _ => query.OrderBy(p => p.ProductName)
                };

                var products = query.ToList();
                return new ObservableCollection<Product>(products);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки товаров: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> AddProductAsync(Product product)
    {
        try
        {
            lock (_dbLock)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка добавления товара: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        try
        {
            lock (_dbLock)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка обновления товара: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteProductAsync(string productArticle)
    {
        try
        {
            lock (_dbLock)
            {
                var product = _context.Products.Find(productArticle);
                if (product != null)
                {
                    _context.Products.Remove(product);
                    _context.SaveChanges();
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка удаления товара: {ex.Message}");
            return false;
        }
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}
