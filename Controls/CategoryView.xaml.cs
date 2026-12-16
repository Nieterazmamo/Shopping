using ShoppingListApp.Models;

namespace ShoppingListApp.Controls;

public partial class CategoryView : ContentView
{
    public event Action<Product>? ProductPurchasedToggled;
    public event Action<Product, double>? ProductQuantityChanged;
    public event Action<Product>? ProductDeleteRequested;
    public event Action? ProductSaved;

    public CategoryView()
    {
        InitializeComponent();
    }

    private void OnToggleExpand(object sender, EventArgs e)
    {
        if (BindingContext is Category cat)
        {
            cat.IsExpanded = !cat.IsExpanded;
        }
    }

    private void OnProductPurchased(Product p) => ProductPurchasedToggled?.Invoke(p);
    private void OnProductQuantityChanged(Product p, double delta) => ProductQuantityChanged?.Invoke(p, delta);
    private void OnProductDelete(Product p) => ProductDeleteRequested?.Invoke(p);
    private void OnProductSaved() => ProductSaved?.Invoke();
}