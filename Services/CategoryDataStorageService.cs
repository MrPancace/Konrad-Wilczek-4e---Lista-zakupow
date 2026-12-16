using ShoppingList.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace ShoppingList.Services
{
    public class CategoryDataStorageService
    {
        public const string DefaultCategoryId = "other";

        const string CategoriesElement = "Categories";
        const string CategoryElement = "Category";
        static readonly string DataFilePath = Path.Combine(FileSystem.AppDataDirectory, "categories.xml");

        static XDocument LoadDocument()
        {
            if (File.Exists(DataFilePath))
            {
                return XDocument.Load(DataFilePath);
            }

            var document = new XDocument(
                new XElement(CategoriesElement,
                    CreateElement(DefaultCategoryId, "Other"),
                    CreateElement(Guid.NewGuid().ToString(), "Diary")
                )
            );

            document.Save(DataFilePath);
            return document;
        }

        static XElement? FindElement(XDocument document, string id)
        {
            return document.Root!
                .Elements(CategoryElement)
                .FirstOrDefault(e => (string?)e.Attribute("Id") == id);
        }

        static XElement CreateElement(string id, string name)
        {
            return new XElement(CategoryElement,
                new XAttribute("Id", id),
                new XElement("Name", name));
        }

        public List<Category> LoadAll()
        {
            XDocument document = LoadDocument();
            XElement root = document.Root!;

            return root.Elements(CategoryElement)
                .Select(e => new Category
                {
                    Id = (string?)e.Attribute("Id") ?? Guid.NewGuid().ToString(),
                    Name = (string?)e.Element("Name") ?? "Kategoria"
                })
                .ToList();
        }

        public void Save(Category category)
        {
            XDocument document = LoadDocument();
            XElement? element = FindElement(document, category.Id);

            if (element == null)
            {
                element = new XElement(CategoryElement, new XAttribute("Id", category.Id));
                document.Root!.Add(element);
            }

            element.SetElementValue("Name", category.Name);
            document.Save(DataFilePath);
        }
    }
}
