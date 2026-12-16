using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Models;
using System.Collections.ObjectModel;

namespace ShoppingList.Models
{
    public partial class Category : ObservableObject
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ExpandIndicatorText))]
        private bool isExpanded = true;

        public string ExpandIndicatorText => IsExpanded ? "▾" : "▸";

        public string EmptyProductsText => "No products :(";

        public ObservableCollection<Product> Products { get; } = new();

        public ObservableCollection<Product> BoughtProducts { get; } = new();
    }
}