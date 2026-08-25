using System;
using System.Collections.Generic;

namespace WarehouseInventory
{
    public interface IInventoryItem { int Id { get; } string Name { get; } int Quantity { get; set; } }

    public class ElectronicItem : IInventoryItem {
        public int Id { get; } public string Name { get; } public int Quantity { get; set; }
        public string Brand { get; } public int WarrantyMonths { get; }
        public ElectronicItem(int id, string name, int qty, string brand, int warranty) { Id = id; Name = name; Quantity = qty; Brand = brand; WarrantyMonths = warranty; }
    }

    public class GroceryItem : IInventoryItem {
        public int Id { get; } public string Name { get; } public int Quantity { get; set; }
        public DateTime ExpiryDate { get; }
        public GroceryItem(int id, string name, int qty, DateTime expiry) { Id = id; Name = name; Quantity = qty; ExpiryDate = expiry; }
    }

    public class DuplicateItemException : Exception { public DuplicateItemException(string msg) : base(msg) {} }
    public class ItemNotFoundException : Exception { public ItemNotFoundException(string msg) : base(msg) {} }
    public class InvalidQuantityException : Exception { public InvalidQuantityException(string msg) : base(msg) {} }

    public class InventoryRepository<T> where T : IInventoryItem {
        private Dictionary<int, T> _items = new Dictionary<int, T>();
        public void AddItem(T item) {
            if (_items.ContainsKey(item.Id)) throw new DuplicateItemException($"Item with ID {item.Id} already exists.");
            _items[item.Id] = item;
        }
        public T GetItemById(int id) {
            if (!_items.TryGetValue(id, out var item)) throw new ItemNotFoundException($"Item with ID {id} not found.");
            return item;
        }
        public void RemoveItem(int id) {
            if (!_items.ContainsKey(id)) throw new ItemNotFoundException($"Cannot remove: Item with ID {id} not found.");
            _items.Remove(id);
        }
        public List<T> GetAllItems() => new List<T>(_items.Values);
        public void UpdateQuantity(int id, int newQuantity) {
            if (newQuantity < 0) throw new InvalidQuantityException("Quantity cannot be negative.");
            var item = GetItemById(id);
            item.Quantity = newQuantity;
        }
    }

    public class WareHouseManager {
        // Changed to public to fix the accessibility error
        public InventoryRepository<ElectronicItem> _electronics = new InventoryRepository<ElectronicItem>();
        public InventoryRepository<GroceryItem> _groceries = new InventoryRepository<GroceryItem>();

        public void SeedData() {
            _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "HP", 24));
            _electronics.AddItem(new ElectronicItem(2, "Phone", 20, "Samsung", 12));
            _groceries.AddItem(new GroceryItem(101, "Milk", 50, DateTime.Now.AddDays(7)));
            _groceries.AddItem(new GroceryItem(102, "Bread", 30, DateTime.Now.AddDays(3)));
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem {
            foreach (var item in repo.GetAllItems()) Console.WriteLine($"[{typeof(T).Name}] {item.Name} (Qty: {item.Quantity})");
        }

        public void TestExceptions() {
            Console.WriteLine("\n--- Testing Exceptions ---");
            try { _electronics.AddItem(new ElectronicItem(1, "Duplicate", 5, "X", 1)); }
            catch (DuplicateItemException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

            try { _groceries.RemoveItem(999); }
            catch (ItemNotFoundException ex) { Console.WriteLine($"Caught: {ex.Message}"); }

            try { _electronics.UpdateQuantity(1, -5); }
            catch (InvalidQuantityException ex) { Console.WriteLine($"Caught: {ex.Message}"); }
        }
    }

    class Program {
        static void Main() {
            var manager = new WareHouseManager();
            manager.SeedData();
            Console.WriteLine("--- Groceries ---"); manager.PrintAllItems(manager._groceries);
            Console.WriteLine("--- Electronics ---"); manager.PrintAllItems(manager._electronics);
            manager.TestExceptions();
        }
    }
}