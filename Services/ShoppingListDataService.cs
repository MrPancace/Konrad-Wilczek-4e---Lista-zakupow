using ShoppingList.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ShoppingList.Services
{
    internal class ShoppingListDataService
    {
        readonly CategoryDataStorageService _categoryStorage = new();
        readonly ProductDataStorageService _productStorage = new();

        public async Task ExportAsync()
        {
            var backupDoc = new XDocument(
                new XElement("ShoppingListBackup",
                    new XElement("Categories", _categoryStorage.LoadAll().Select(c =>
                        new XElement("Category",
                            new XAttribute("Id", c.Id),
                            new XElement("Name", c.Name)
                        ))),
                    new XElement("Products", _productStorage.LoadAll().Select(p =>
                        new XElement("Product",
                            new XAttribute("Id", string.IsNullOrEmpty(p.Id) ? Guid.NewGuid().ToString() : p.Id),
                            new XElement("Name", p.Name),
                            new XElement("Unit", p.Unit),
                            new XElement("Quantity", p.Quantity),
                            new XElement("IsBought", p.IsBought),
                            new XElement("IsOptional", p.IsOptional),
                            new XElement("CategoryId", p.CategoryId)
                        )))
                )
            );

            var exportPath = Path.Combine(FileSystem.CacheDirectory, "shopping-list-backup.xml");
            await using (var stream = File.Create(exportPath))
                await backupDoc.SaveAsync(stream, SaveOptions.None, CancellationToken.None);

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Share shopping list",
                File = new ShareFile(exportPath)
            });
        }

        public async Task<bool> ImportAsync()
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Import shopping list" });
            if (result is null) return false;

            await using var stream = await result.OpenReadAsync();
            var doc = await XDocument.LoadAsync(stream, LoadOptions.None, CancellationToken.None);

            if (doc.Root?.Name != "ShoppingListBackup") return false;

            var categories = doc.Root.Element("Categories")?.Elements("Category") ?? [];
            foreach (var el in categories)
            {
                _categoryStorage.Save(new Category
                {
                    Id = (string ?)el.Attribute("Id") is { Length: > 0 } id ? id : Guid.NewGuid().ToString(),
                    Name = (string?)el.Element("Name") ?? "Category"
                });
            }

            var products = doc.Root.Element("Products")?.Elements("Product") ?? [];
            foreach (var el in products)
            {
                _productStorage.Save(new Product
                {
                    Id = (string?)el.Attribute("Id") is { Length: > 0 } id ? id : Guid.NewGuid().ToString(),
                    Name = (string?)el.Element("Name") ?? "Product",
                    Unit = (string?)el.Element("Unit") ?? "pieces",
                    Quantity = (double?)el.Element("Quantity") ?? 1,
                    IsBought = (bool?)el.Element("IsBought") ?? false,
                    IsOptional = (bool?)el.Element("IsOptional") ?? false,
                    CategoryId = (string?)el.Element("CategoryId") ?? CategoryDataStorageService.DefaultCategoryId
                });
            }

            return true;
        }
    }
}
