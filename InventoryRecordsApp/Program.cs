using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace InventoryRecordsApp
{
    public interface IInventoryEntity { int Id { get; } }
    public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

    public class InventoryLogger<T> where T : IInventoryEntity {
        private List<T> _log = new List<T>();
        private string _filePath;

        public InventoryLogger(string filePath) { _filePath = filePath; }

        public void Add(T item) => _log.Add(item);
        public List<T> GetAll() => _log;

        public void SaveToFile() {
            try {
                var json = JsonSerializer.Serialize(_log, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            } catch (Exception ex) { Console.WriteLine($"Save error: {ex.Message}"); }
        }

        public void LoadFromFile() {
            try {
                if (File.Exists(_filePath)) {
                    var json = File.ReadAllText(_filePath);
                    _log = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
                }
            } catch (Exception ex) { Console.WriteLine($"Load error: {ex.Message}"); }
        }
    }

    public class InventoryApp {
        private InventoryLogger<InventoryItem> _logger;

        public InventoryApp() {
            _logger = new InventoryLogger<InventoryItem>("inventory_data.json");
        }

        public void SeedSampleData() {
            _logger.Add(new InventoryItem(1, "Laptop", 10, DateTime.Now));
            _logger.Add(new InventoryItem(2, "Mouse", 50, DateTime.Now));
            _logger.Add(new InventoryItem(3, "Keyboard", 30, DateTime.Now));
        }

        public void SaveData() => _logger.SaveToFile();
        public void LoadData() => _logger.LoadFromFile();

        public void PrintAllItems() {
            Console.WriteLine("--- Loaded Inventory ---");
            foreach (var item in _logger.GetAll()) {
                Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Qty: {item.Quantity}, Added: {item.DateAdded:d}");
            }
        }
    }

    class Program {
        static void Main() {
            var app = new InventoryApp();
            app.SeedSampleData();
            app.SaveData();
            Console.WriteLine("Data saved to disk.");

            Console.WriteLine("\n--- Simulating New Session ---");
            var newApp = new InventoryApp();
            newApp.LoadData();
            newApp.PrintAllItems();
        }
    }
}