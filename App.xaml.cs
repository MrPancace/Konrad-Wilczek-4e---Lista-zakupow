using ShoppingList.Pages;

namespace ShoppingList
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new ShoppingListPage());
        }
    }
}