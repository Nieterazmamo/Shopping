namespace ShoppingListApp.Models;

public class Ingredient
{
    public string Name { get; set; } = string.Empty;
    public double Quantity { get; set; } = 1;
    public string Unit { get; set; } = "szt.";
    public string CategoryName { get; set; } = "Nabiał";
}

public class Recipe
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public List<Ingredient> Ingredients { get; set; } = new();
}

public class SaveData
{
    public List<Category> Categories { get; set; } = new();
    public List<Recipe> Recipes { get; set; } = new();
}