using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Services;
using ShoppingList.ViewModels;
using System.Collections.ObjectModel;
using System.Linq;

namespace ShoppingList.Models.ViewModels
{
    public partial class AllCategoriesViewModel : CategoryViewModel
    {
        readonly CategoryDataStorageService categoryDataStorageService = new();

        [ObservableProperty]
        ObservableCollection<Category> categories = new();

        [ObservableProperty]
        string newCategoryName = string.Empty;

        public string SelectedCategoryId => Category.Id;

        public void Load()
        {
            Categories.Clear();

            foreach (var category in categoryDataStorageService.LoadAll())
            {
                Categories.Add(category);
            }

            if (Categories.Count > 0)
            {
                Category = Categories.ElementAt(0);
            }
        }

        [RelayCommand]
        private void AddCategory()
        {
            var name = NewCategoryName.Trim();
            if (name.Length == 0) return;

            var category = new Category { Name = name };
            categoryDataStorageService.Save(category);
            Categories.Add(category);

            Category = category;
            NewCategoryName = string.Empty;
        }

        public void PlaceProduct(Product product, bool expandCategory = false)
        {
            var newCategory = Categories.FirstOrDefault(c => c.Id == product.CategoryId);
            if (newCategory is null) return;

            RemoveProduct(product);

            if (product.IsBought)
            {
                newCategory.BoughtProducts.Add(product);
            }
            else
            {
                newCategory.Products.Add(product);
            }

            if (expandCategory)
            {
                newCategory.IsExpanded = true;
            }
        }

        public void RemoveProduct(Product product)
        {
            foreach (var category in Categories)
            {
                category.Products.Remove(product);
                category.BoughtProducts.Remove(product);
            }
        }

        public void UpdateProductStatus(Product product)
        {
            var category = Categories.FirstOrDefault(c => c.Id == product.CategoryId);
            if (category is null) return;

            if (product.IsBought)
            {
                category.Products.Remove(product);
                if (!category.BoughtProducts.Contains(product))
                    category.BoughtProducts.Add(product);
            }
            else
            {
                category.BoughtProducts.Remove(product);
                if (!category.Products.Contains(product))
                    category.Products.Add(product);
            }
        }

        [RelayCommand]
        public void ToggleProductBought(Product? product)
        {
            if (product is null) return;

            UpdateProductStatus(product);
        }
    }
}