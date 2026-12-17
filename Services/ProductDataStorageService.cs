using ShoppingList.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace ShoppingList.Services
{
    public class ProductDataStorageService
    {
        const string ProductsElement = "Products";
        const string ProductElement = "Product";
        static readonly string DataFilePath = Path.Combine(FileSystem.AppDataDirectory, "products.xml");

        static XDocument LoadDocument()
        {
            return File.Exists(DataFilePath)
                ? XDocument.Load(DataFilePath)
                : new XDocument(new XElement(ProductsElement));
        }

        static XElement? FindElement(XDocument document, string id)
        {
            return document.Root!
                .Elements(ProductElement)
                .FirstOrDefault(e => (string?)e.Attribute("Id") == id);
        }

        static Product ReadFrom(XElement element)
        {
            return new Product
            {
                Id = (string?)element.Attribute("Id") ?? Guid.NewGuid().ToString(),
                Name = (string?)element.Element("Name") ?? "Product",
                Unit = (string?)element.Element("Unit") ?? "pieces",
                Quantity = (int?)element.Element("Quantity") ?? 1,
                IsBought = (bool?)element.Element("IsBought") ?? false,
                IsOptional = (bool?)element.Element("IsOptional") ?? false,
                CategoryId = (string?)element.Element("CategoryId") ?? CategoryDataStorageService.DefaultCategoryId
            };
        }

        public List<Product> LoadAll()
        {
            return LoadDocument().Root!
                .Elements(ProductElement)
                .Select(ReadFrom)
                .ToList();
        }

        public void Save(Product product)
        {
            if (string.IsNullOrEmpty(product.Id))
            {
                product.Id = Guid.NewGuid().ToString();
            }

            XDocument document = LoadDocument();
            XElement? element = FindElement(document, product.Id);

            if (element == null)
            {
                element = new XElement(ProductElement, new XAttribute("Id", product.Id));
                document.Root!.Add(element);
            }

            element.SetElementValue("Name", product.Name);
            element.SetElementValue("Unit", product.Unit);
            element.SetElementValue("Quantity", XmlConvert.ToString(product.Quantity));
            element.SetElementValue("IsBought", XmlConvert.ToString(product.IsBought));
            element.SetElementValue("IsOptional", XmlConvert.ToString(product.IsOptional));
            element.SetElementValue("CategoryId", product.CategoryId);

            document.Save(DataFilePath);
        }

        public bool Delete(Product product)
        {
            if (string.IsNullOrEmpty(product.Id)) return false;

            XDocument document = LoadDocument();
            XElement? element = FindElement(document, product.Id);
            if (element == null) return false;

            element.Remove();
            document.Save(DataFilePath);
            return true;
        }
    }
}
