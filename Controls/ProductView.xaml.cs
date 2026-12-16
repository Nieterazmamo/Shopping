using ShoppingListApp.Models;

namespace ShoppingListApp.Controls;

public partial class ProductView : ContentView
{
    public event Action<Product>? PurchasedToggled;
    public event Action<Product, double>? QuantityChanged;
    public event Action<Product>? DeleteRequested;
    public event Action? Saved;

    public ProductView()
    {
        InitializeComponent();
    }

    private void OnCheckChanged(object sender, CheckedChangedEventArgs e)
    {
        if (BindingContext is Product p) PurchasedToggled?.Invoke(p);
    }

    private void OnMinusClicked(object sender, EventArgs e)
    {
        if (BindingContext is Product p) QuantityChanged?.Invoke(p, -1);
    }

    private void OnPlusClicked(object sender, EventArgs e)
    {
        if (BindingContext is Product p) QuantityChanged?.Invoke(p, 1);
    }

    private void OnQuantityChanged(object sender, EventArgs e)
    {
        Saved?.Invoke();
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        if (BindingContext is Product p) DeleteRequested?.Invoke(p);
    }
}