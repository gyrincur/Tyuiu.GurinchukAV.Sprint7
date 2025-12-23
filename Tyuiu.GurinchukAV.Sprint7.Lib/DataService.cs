using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Tyuiu.GurinchukAV.Sprint7.Lib
{
    public class DataService
    {
        public void SaveToCsv(List<Product> products, string filePath)
        {
            var lines = products.Select(p =>
                $"{p.Code}|{p.Name}|{p.Quantity}|{p.Price}|{p.Supplier}");
            File.WriteAllLines(filePath, lines);
        }

        public List<Product> LoadFromCsv(string filePath)
        {
            if (!File.Exists(filePath)) return new List<Product>();

            var lines = File.ReadAllLines(filePath);
            var products = new List<Product>();

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length != 5) continue;

                if (decimal.TryParse(parts[3].Replace('.', ','), out var price) &&
                    int.TryParse(parts[2], out var qty))
                {
                    products.Add(new Product
                    {
                        Code = parts[0],
                        Name = parts[1],
                        Quantity = qty,
                        Price = price,
                        Supplier = parts[4]
                    });
                }
            }
            return products;
        }

        public Product FindByCode(List<Product> products, string code)
        {
            return products.FirstOrDefault(p => p.Code == code);
        }

        public List<Product> SortByName(List<Product> products)
        {
            return products.OrderBy(p => p.Name).ToList();
        }

        public List<Product> FilterBySupplier(List<Product> products, string supplier)
        {
            return string.IsNullOrWhiteSpace(supplier)
                ? products
                : products.Where(p => p.Supplier.Equals(supplier, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public decimal CalculateTotalValue(List<Product> products)
        {
            return products.Sum(p => p.Price * p.Quantity);
        }

        public void UpsertProduct(List<Product> products, Product newProduct)
        {
            var existing = FindByCode(products, newProduct.Code);
            if (existing != null)
            {
                existing.Name = newProduct.Name;
                existing.Quantity = newProduct.Quantity;
                existing.Price = newProduct.Price;
                existing.Supplier = newProduct.Supplier;
            }
            else
            {
                products.Add(newProduct);
            }
        }

        public Dictionary<string, int> GetSupplierDistribution(List<Product> products)
        {
            return products
                .GroupBy(p => p.Supplier)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Quantity));
        }
    }
}
