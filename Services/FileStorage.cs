using System.Text.Json;
using ShoppingListApp.Models;

namespace ShoppingListApp.Services;

public class FileStorage
{
    private readonly string _path = Path.Combine(FileSystem.AppDataDirectory, "shopping.json");

    public async Task<SaveData> LoadAsync()
    {
        if (!File.Exists(_path))
        {
            var startData = CreateDefaultData();
            await SaveAsync(startData);
            return startData;
        }

        string json = await File.ReadAllTextAsync(_path);
        return JsonSerializer.Deserialize<SaveData>(json) ?? CreateDefaultData();
    }

    public async Task SaveAsync(SaveData data)
    {
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_path, json);
    }

    public async Task ExportAsync(IEnumerable<Category> categories)
    {
        string exportFile = Path.Combine(FileSystem.CacheDirectory, "lista_zakupow.json");
        string json = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(exportFile, json);

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Udostępnij listę zakupów",
            File = new ShareFile(exportFile)
        });
    }

    public async Task<List<Category>?> ImportAsync()
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Wybierz plik JSON z listą"
        });

        if (result == null) return null;

        using var stream = await result.OpenReadAsync();
        return await JsonSerializer.DeserializeAsync<List<Category>>(stream);
    }

    private SaveData CreateDefaultData()
    {
        var nabial = new Category { Name = "Nabiał" };
        var warzywa = new Category { Name = "Warzywa" };
        var inne = new Category { Name = "Inne" };

        nabial.Products.Add(new Product
        {
            Name = "Mleko",
            Quantity = 1,
            Unit = "l",
            Store = "Biedronka",
            CategoryId = nabial.Id
        });

        var przepisy = new List<Recipe>
        {
            new Recipe
            {
                Title = "Naleśniki",
                Ingredients = new List<Ingredient>
                {
                    new() { Name = "Mleko", Quantity = 0.5, Unit = "l", CategoryName = "Nabiał" },
                    new() { Name = "Jajka", Quantity = 2, Unit = "szt.", CategoryName = "Nabiał" },
                    new() { Name = "Mąka", Quantity = 0.3, Unit = "kg", CategoryName = "Inne" }
                }
            },
            new Recipe
            {
                Title = "Sałatka pomidorowa",
                Ingredients = new List<Ingredient>
                {
                    new() { Name = "Pomidor", Quantity = 4, Unit = "szt.", CategoryName = "Warzywa" },
                    new() { Name = "Ogórek", Quantity = 2, Unit = "szt.", CategoryName = "Warzywa" },
                    new() { Name = "Śmietana", Quantity = 1, Unit = "opak.", CategoryName = "Nabiał" }
                }
            }
        };

        return new SaveData
        {
            Categories = new List<Category> { nabial, warzywa, inne },
            Recipes = przepisy
        };
    }
}