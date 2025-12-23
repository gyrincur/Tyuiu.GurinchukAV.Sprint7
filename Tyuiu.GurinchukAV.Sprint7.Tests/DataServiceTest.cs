using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GurinchukAV.Sprint7.Lib;
using System.Collections.Generic;
using System.IO;

namespace Tyuiu.GurinchukAV.Sprint7.Tests
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CalculateTotalValue_ReturnsCorrectSum()
        {
            var service = new DataService();
            var products = new List<Product>
            {
                new Product { Price = 100m, Quantity = 2 },
                new Product { Price = 50.5m, Quantity = 1 }
            };
            var total = service.CalculateTotalValue(products);
            Assert.AreEqual(250.5m, total);
        }

        [TestMethod]
        public void FilterBySupplier_ReturnsMatching()
        {
            var service = new DataService();
            var products = new List<Product>
            {
                new Product { Code = "A", Supplier = "Alpha" },
                new Product { Code = "B", Supplier = "Beta" },
                new Product { Code = "C", Supplier = "Alpha" }
            };
            var result = service.FilterBySupplier(products, "alpha");
            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void SortByName_SortsCorrectly()
        {
            var service = new DataService();
            var products = new List<Product>
            {
                new Product { Name = "Яблоко" },
                new Product { Name = "Апельсин" }
            };
            var sorted = service.SortByName(products);
            Assert.AreEqual("Апельсин", sorted[0].Name);
        }

        [TestMethod]
        public void Upsert_AddsNewAndUpdatesExisting()
        {
            var service = new DataService();
            var list = new List<Product>();
            service.UpsertProduct(list, new Product { Code = "X", Name = "Old", Quantity = 1, Price = 10, Supplier = "S" });
            service.UpsertProduct(list, new Product { Code = "X", Name = "New", Quantity = 5, Price = 20, Supplier = "T" });
            Assert.AreEqual(1, list.Count);
            Assert.AreEqual("New", list[0].Name);
            Assert.AreEqual(5, list[0].Quantity);
        }

        [TestMethod]
        public void SaveAndLoad_PreservesData()
        {
            var filePath = "test_data.csv";
            var service = new DataService();
            var original = new List<Product>
            {
                new Product { Code = "T1", Name = "Товар", Quantity = 3, Price = 99.9m, Supplier = "Поставщик" }
            };

            service.SaveToCsv(original, filePath);
            var loaded = service.LoadFromCsv(filePath);

            Assert.AreEqual(1, loaded.Count);
            Assert.AreEqual("T1", loaded[0].Code);
            Assert.AreEqual("Товар", loaded[0].Name);
            Assert.AreEqual(3, loaded[0].Quantity);
            Assert.AreEqual(99.9m, loaded[0].Price);
            Assert.AreEqual("Поставщик", loaded[0].Supplier);

            File.Delete(filePath);
        }
    }
}
