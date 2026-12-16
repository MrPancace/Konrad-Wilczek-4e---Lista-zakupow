using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Models;

namespace ShoppingList.ViewModels
{
    public partial class ProductViewModel : ObservableObject
    {
        [ObservableProperty]
        private Product product;

        public ProductViewModel()
        {
            product = new Product();
        }

        public ProductViewModel(Product product)
        {
            this.product = product;
        }

        public bool HasValidName => !string.IsNullOrWhiteSpace(Product.Name)&&!string.IsNullOrWhiteSpace(Product.CategoryId)&&Product.Quantity > 0;

        public void Reset()
        {
            Product = new Product { Unit = "pieces", CategoryId = "other" };
            
        }
    }
}