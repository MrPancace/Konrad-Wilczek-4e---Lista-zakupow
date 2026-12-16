using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Models;

namespace ShoppingList.ViewModels
{
    public partial class CategoryViewModel : ObservableObject
    {
        [ObservableProperty]
        private Category category;

        public CategoryViewModel()
        {
            category = new Category();
        }

        public CategoryViewModel(Category category)
        {
            this.category = category;
        }

        public string Id => Category.Id;

        [RelayCommand]
        private void ToggleExpanded(Category? targetCategory)
        {
            var cat = targetCategory ?? Category;
            if (cat is null) return;

            cat.IsExpanded = !cat.IsExpanded;
        }
    }
}