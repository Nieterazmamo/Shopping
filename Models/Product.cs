using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ShoppingListApp.Models;

public class Product : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private string _unit = "szt.";
    private double _quantity = 1;
    private bool _isPurchased;
    private bool _isOptional;
    private string _store = "Dowolny";

    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CategoryId { get; set; }

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public string Unit
    {
        get => _unit;
        set { _unit = value; OnPropertyChanged(); }
    }

    public double Quantity
    {
        get => _quantity;
        set { _quantity = value; OnPropertyChanged(); }
    }

    public bool IsPurchased
    {
        get => _isPurchased;
        set { _isPurchased = value; OnPropertyChanged(); }
    }

    public bool IsOptional
    {
        get => _isOptional;
        set { _isOptional = value; OnPropertyChanged(); }
    }

    public string Store
    {
        get => _store;
        set { _store = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
}