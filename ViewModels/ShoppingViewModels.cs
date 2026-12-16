using ShoppingListApp.Models;
using ShoppingListApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace ShoppingListApp.ViewModels;

public class ShoppingViewModel : INotifyPropertyChanged
{
    private readonly FileStorage _storage;
    private SaveData _data = new();
    private string _selectedStoreFilter = "Wszystkie";

    public ObservableCollection<Category> Categories { get; } = new();
    public ObservableCollection<Category> DisplayedCategories { get; } = new();
    public ObservableCollection<Recipe> Recipes { get; } = new();

    public List<string> Units { get; } = new() { "szt.", "kg", "g", "l", "ml", "opak." };
    public List<string> Stores { get; } = new() { "Dowolny", "Biedronka", "Lidl", "Selgros" };
    public List<string> StoreFilters { get; } = new() { "Wszystkie", "Dowolny", "Biedronka", "Lidl", "Selgros" };

    public string SelectedStoreFilter
    {
        get => _selectedStoreFilter;
        set
        {
            _selectedStoreFilter = value;
            OnPropertyChanged();
            RefreshDisplayedCategories();
        }
    }

    public ShoppingViewModel(FileStorage storage)
    {
        _storage = storage;
    }

    public async Task LoadAsync()
    {
        _data = await _storage.LoadAsync();

        Categories.Clear();
        foreach (var cat in _data.Categories)
        {
            SortCategoryProducts(cat);
            Categories.Add(cat);
        }

        Recipes.Clear();
        foreach (var rec in _data.Recipes)
        {
            Recipes.Add(rec);
        }

        RefreshDisplayedCategories();
    }

    public void RefreshDisplayedCategories()
    {
        DisplayedCategories.Clear();

        foreach (var cat in Categories)
        {
            var filteredCategory = new Category
            {
                Id = cat.Id,
                Name = cat.Name,
                IsExpanded = cat.IsExpanded
            };

            var matchingProducts = SelectedStoreFilter == "Wszystkie"
                ? cat.Products
                : cat.Products.Where(p => p.Store == SelectedStoreFilter);

            foreach (var prod in matchingProducts)
            {
                filteredCategory.Products.Add(prod);
            }

            DisplayedCategories.Add(filteredCategory);
        }
    }

    public void SortCategoryProducts(Category category)
    {
        var ordered = category.Products.OrderBy(p => p.IsPurchased).ToList();
        category.Products.Clear();
        foreach (var item in ordered)
        {
            category.Products.Add(item);
        }
    }

    public async Task AddCategoryAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;

        var cat = new Category { Name = name.Trim() };
        _data.Categories.Add(cat);
        Categories.Add(cat);
        RefreshDisplayedCategories();
        await _storage.SaveAsync(_data);
    }

    public async Task AddProductAsync(string name, double quantity, string unit, string store, bool isOptional, Category? category)
    {
        if (string.IsNullOrWhiteSpace(name) || category == null) return;

        var product = new Product
        {
            Name = name.Trim(),
            Quantity = quantity > 0 ? quantity : 1,
            Unit = unit,
            Store = store,
            IsOptional = isOptional,
            CategoryId = category.Id
        };

        category.Products.Add(product);
        SortCategoryProducts(category);
        RefreshDisplayedCategories();
        await _storage.SaveAsync(_data);
    }

    public async Task TogglePurchasedAsync(Product product)
    {
        await _storage.SaveAsync(_data);
    }

    public async Task ChangeQuantityAsync(Product product, double delta)
    {
        double next = product.Quantity + delta;
        if (next >= 0.1)
        {
            product.Quantity = Math.Round(next, 2);
            await _storage.SaveAsync(_data);
        }
    }

    public async Task DeleteProductAsync(Product product)
    {
        var cat = Categories.FirstOrDefault(c => c.Id == product.CategoryId);
        cat?.Products.Remove(product);
        RefreshDisplayedCategories();
        await _storage.SaveAsync(_data);
    }

    public async Task ExportAsync() => await _storage.ExportAsync(Categories);

    public async Task ImportAsync()
    {
        var imported = await _storage.ImportAsync();
        if (imported == null) return;

        _data.Categories = imported;
        Categories.Clear();
        foreach (var c in _data.Categories)
        {
            SortCategoryProducts(c);
            Categories.Add(c);
        }
        RefreshDisplayedCategories();
        await _storage.SaveAsync(_data);
    }

    public async Task<bool> AddRecipeAsync(string title, string ingredientsText)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(ingredientsText))
            return false;

        var list = new List<Ingredient>();
        var lines = ingredientsText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            // Format linii: Nazwa;Ilość;Jednostka;Kategoria
            var parts = line.Split(';');
            if (parts.Length >= 3)
            {
                string qtyText = parts[1].Trim().Replace(',', '.');
                if (double.TryParse(qtyText, NumberStyles.Any, CultureInfo.InvariantCulture, out double q) && q > 0)
                {
                    list.Add(new Ingredient
                    {
                        Name = parts[0].Trim(),
                        Quantity = q,
                        Unit = parts[2].Trim(),
                        CategoryName = parts.Length >= 4 && !string.IsNullOrWhiteSpace(parts[3])
                            ? parts[3].Trim()
                            : "Inne"
                    });
                }
            }
        }

        if (list.Count == 0)
            return false;

        var recipe = new Recipe { Title = title.Trim(), Ingredients = list };
        _data.Recipes.Add(recipe);
        Recipes.Add(recipe);
        await _storage.SaveAsync(_data);
        return true;
    }

    public async Task ImportRecipeIngredientsAsync(Recipe recipe)
    {
        foreach (var ing in recipe.Ingredients)
        {
            var cat = Categories.FirstOrDefault(c => c.Name.Equals(ing.CategoryName, StringComparison.OrdinalIgnoreCase));
            if (cat == null)
            {
                cat = new Category { Name = ing.CategoryName };
                _data.Categories.Add(cat);
                Categories.Add(cat);
            }

            cat.Products.Add(new Product
            {
                Name = ing.Name,
                Quantity = ing.Quantity,
                Unit = ing.Unit,
                CategoryId = cat.Id
            });

            SortCategoryProducts(cat);
        }

        RefreshDisplayedCategories();
        await _storage.SaveAsync(_data);
    }
    public async Task MovePurchasedToEndAsync()
    {
        foreach (var cat in Categories)
        {
            SortCategoryProducts(cat);
        }
        RefreshDisplayedCategories();
        await _storage.SaveAsync(_data);
    }

    public async Task SaveAsync() => await _storage.SaveAsync(_data);

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
}
