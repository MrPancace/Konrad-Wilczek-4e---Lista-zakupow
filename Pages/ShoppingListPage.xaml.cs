using ShoppingList.Models.ViewModels;

namespace ShoppingList.Pages;

public partial class ShoppingListPage : ContentPage
{
    public ShoppingListPage()
    {
        InitializeComponent();
        BindingContext = new AllProductsViewModel();
    }
}
