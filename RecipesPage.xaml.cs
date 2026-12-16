using ShoppingListApp.Models;
using ShoppingListApp.ViewModels;

namespace ShoppingListApp;

public partial class RecipesPage : ContentPage
{
    private readonly ShoppingViewModel _vm;

    public RecipesPage(ShoppingViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    private async void OnAddRecipeClicked(object sender, EventArgs e)
    {
        bool saved = await _vm.AddRecipeAsync(TitleEntry.Text ?? "", IngredientsEditor.Text ?? "");
        if (!saved)
        {
            await DisplayAlert("Uwaga", "Wpisz nazwę przepisu i składniki w formacie: Nazwa;Ilość;Jednostka;Kategoria", "OK");
            return;
        }

        TitleEntry.Text = string.Empty;
        IngredientsEditor.Text = string.Empty;
        await DisplayAlert("Zapisano", "Przepis został dodany.", "OK");
    }

    private async void OnImportIngredientsClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Recipe recipe)
        {
            await _vm.ImportRecipeIngredientsAsync(recipe);
            await DisplayAlert("Gotowe", "Składniki dodano do listy zakupów.", "OK");
        }
    }
}