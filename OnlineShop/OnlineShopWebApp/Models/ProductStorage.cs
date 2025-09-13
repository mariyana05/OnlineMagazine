using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;


namespace OnlineShopWebApp.Models

{
    public static class ProductStorage
    {
        private static readonly string _jsonFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "data", "products.json");
        public static void InitializeProducts()
        {
           ResetIdCounter();
           if (!File.Exists(_jsonFilePath))
           {
              var inicialProduct = new List<Product>
              {
                  new Product("Name1", 100.0m, "Description1"),
                  new Product("Name2", 200.0m, "Description2"),
                  new Product("Name3", 300.0m, "Description3")

              };
              var options = new JsonSerializerOptions
              {
                  WriteIndented = true
              };
              var json = JsonSerializer.Serialize(inicialProduct, options);

              var dirictory = Path.GetDirectoryName(_jsonFilePath);
              if (!Directory.Exists(dirictory))
              {
                  Directory.CreateDirectory(dirictory);
              }
                File.WriteAllText(_jsonFilePath, json);
           }
        }
        public static List<Product> GetAll()
        {
            if (!File.Exists(_jsonFilePath))
            {
                InitializeProducts();
            }
            var json = File.ReadAllText(_jsonFilePath);
            return JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
        }
        
        public static Product? GetById(int id)
        {
            var products = GetAll();
            return products.FirstOrDefault (x => x.Id == id);
        }
        private static void ResetIdCounter()
        {
            var fieldInfo = typeof(Product)
                .GetField("_productIdCounter", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
                fieldInfo?.SetValue(null, 1);
        }
    }
}
