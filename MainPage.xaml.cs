using ShoppingListApp.Models;
using ShoppingListApp.ViewModels;

namespace ShoppingListApp;

public partial class MainPage : ContentPage
{
    private readonly ShoppingViewModel _vm;

    public MainPage(ShoppingViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.Categories.Count == 0)
        {
            await _vm.LoadAsync();
        }

        if (CategoryPicker.SelectedItem == null && _vm.Categories.Count > 0)
            CategoryPicker.SelectedItem = _vm.Categories[0];
    }

    private async void OnAddCategoryClicked(object sender, EventArgs e)
    {
        await _vm.AddCategoryAsync(CategoryEntry.Text ?? "");
        CategoryEntry.Text = string.Empty;
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        double.TryParse(QuantityEntry.Text, out double qty);
        string unit = UnitPicker.SelectedItem?.ToString() ?? "szt.";
        string store = StorePicker.SelectedItem?.ToString() ?? "Dowolny";
        var cat = CategoryPicker.SelectedItem as Category;

        await _vm.AddProductAsync(ProductNameEntry.Text ?? "", qty, unit, store, OptionalCheckBox.IsChecked, cat);

        ProductNameEntry.Text = string.Empty;
        QuantityEntry.Text = "1";
        OptionalCheckBox.IsChecked = false;
    }

    private async void OnPurchasedToggled(Product p) => await _vm.TogglePurchasedAsync(p);
    private async void OnQuantityChanged(Product p, double delta) => await _vm.ChangeQuantityAsync(p, delta);
    private async void OnDeleteRequested(Product p) => await _vm.DeleteProductAsync(p);
    private async void OnSaved() => await _vm.SaveAsync();

    private async void OnExportClicked(object sender, EventArgs e) => await _vm.ExportAsync();
    private async void OnImportClicked(object sender, EventArgs e) => await _vm.ImportAsync();
}