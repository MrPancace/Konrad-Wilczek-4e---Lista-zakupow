using CommunityToolkit.Mvvm.ComponentModel;

namespace ShoppingList.Models
{
    public partial class Product : ObservableObject
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private double quantity = 1;

        [ObservableProperty]
        private string unit = "pieces";

        [ObservableProperty]
        private bool isBought = false;

        [ObservableProperty]
        private bool isOptional = false;

        [ObservableProperty]
        private string categoryId = string.Empty;

        public string OptionalLabelText => "Optional";
        public string DeleteButtonText => "Delete";
    }
}