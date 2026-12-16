using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShoppingList.Services;
using ShoppingList.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShoppingList.Models.ViewModels
{
    public partial class AllProductsViewModel : ProductViewModel
    {
        readonly ProductDataStorageService productDataStorageService = new();
        readonly ShoppingListDataService _dataService = new();

        public AllProductsViewModel()
        {
            Load();
        }

        public AllCategoriesViewModel CategoriesVm { get; } = new();

        public List<string> Units { get; } = new() { "pieces", "kg", "g", "l", "ml", "packs" };

        [RelayCommand]
        public void Load()
        {
            CategoriesVm.Load();

            foreach (var item in productDataStorageService.LoadAll())
            {
                CategoriesVm.PlaceProduct(item);
            }
        }

        [RelayCommand]
        private void Save(Product? productToSave)
        {
            var target = productToSave ?? Product;
            if (target == null || string.IsNullOrWhiteSpace(target.Name)) return;

            target.Name = target.Name.Trim();

            if (target == Product)
            {
                target.CategoryId = CategoriesVm.SelectedCategoryId;
            }

            productDataStorageService.Save(target);
            CategoriesVm.PlaceProduct(target, expandCategory: true);

            if (target == Product)
            {
                Reset();
            }
        }

        [RelayCommand]
        private void Delete(Product? product)
        {
            if (product == null || !productDataStorageService.Delete(product)) return;

            CategoriesVm.RemoveProduct(product);
        }

        [RelayCommand]
        private void ToggleProductBought(Product? product)
        {
            if (product is null) return;

            product.IsBought = !product.IsBought;
            productDataStorageService.Save(product);
            CategoriesVm.UpdateProductStatus(product);
        }

        [RelayCommand]
        private async Task ExportListAsync()
        {
            await _dataService.ExportAsync();
        }

        [RelayCommand]
        private async Task ImportListAsync()
        {
            var imported = await _dataService.ImportAsync();
            if (imported) Load();
        }
    }
}