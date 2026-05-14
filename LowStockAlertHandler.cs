using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _23._05._2026
{
    // Делегат для события низкого остатка
    public delegate void LowStockAlertHandler(string itemName, int currentQuantity);

    public class WarehouseManager<T> where T : class, IInventoryItem
    {
        // Использование Dictionary<string, T> для быстрого доступа по имени (ключ уникален)
        // поиск, удаление, обновление по имени за O(1) – оптимально для склада.
        private Dictionary<string, T> storage = new Dictionary<string, T>();

        // Событие, возникающее при количестве <= 5
        public event LowStockAlertHandler OnLowStock;

        // Добавление товара
        public bool Add(T item)
        {
            if (storage.ContainsKey(item.Name))
            {
                Console.WriteLine($"Товар с именем {item.Name} уже существует.");
                return false;
            }
            storage[item.Name] = item;
            return true;
        }

        // Удаление по имени
        public bool Remove(string name)
        {
            return storage.Remove(name);
        }

        // Обновление количества, генерация события при низком остатке (≤5)
        public bool UpdateQuantity(string name, int newQuantity)
        {
            if (!storage.ContainsKey(name))
            {
                Console.WriteLine($"Товар {name} не найден.");
                return false;
            }
            if (newQuantity < 0)
            {
                Console.WriteLine("Количество не может быть отрицательным.");
                return false;
            }

            T item = storage[name];
            int oldQuantity = item.Quantity;
            item.Quantity = newQuantity;

            if (newQuantity <= 5 && oldQuantity > 5) // только при переходе через порог
            {
                OnLowStock?.Invoke(name, newQuantity);
            }
            return true;
        }

        // Получение всех товаров (IEnumerable)
        public IEnumerable<T> GetAllItems()
        {
            return storage.Values.AsEnumerable();
        }

        // Получить товар по имени
        public T GetItem(string name)
        {
            storage.TryGetValue(name, out var item);
            return item;
        }

        // 2.4. Аналитика через LINQ

        public IEnumerable<T> GetLowStockItems(int threshold)
        {
            return storage.Values
                .Where(item => item.Quantity <= threshold)
                .OrderBy(item => item.Name);
        }

        public IEnumerable<IGrouping<string, T>> GetItemsByCategory()
        {
            return storage.Values
                .GroupBy(item => item.Category.Name);
        }

        public decimal GetTotalInventoryValue()
        {
            return storage.Values
                .Sum(item => item.Price * item.Quantity);
        }

        public IEnumerable<string> GetTopCategoriesByValue(int count)
        {
            return storage.Values
                .GroupBy(item => item.Category.Name)
                .Select(g => new { Category = g.Key, TotalValue = g.Sum(item => item.Price * item.Quantity) })
                .OrderByDescending(x => x.TotalValue)
                .Take(count)
                .Select(x => x.Category);
        }
    }
}
