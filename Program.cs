using System;
using System.Linq;

namespace _23._05._2026
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Умный склад: мониторинг и аналитика ===\n");

            // Создаём категории
            CategoryInfo electronics = new CategoryInfo("Электроника", "ELEC");
            CategoryInfo booksCat = new CategoryInfo("Книги", "BOOK");

            // Создаём менеджер для товаров типа IInventoryItem 
            WarehouseManager<IInventoryItem> warehouse = new WarehouseManager<IInventoryItem>();

            // Подписка на событие низкого остатка
            warehouse.OnLowStock += (name, qty) => Console.WriteLine($"⚠️ ВНИМАНИЕ: товар '{name}' почти закончился! Осталось {qty} шт.");

            // Добавляем товары
            Console.WriteLine("--- Добавление товаров ---");
            Book book1 = new Book("Война и мир", 500m, 10, booksCat);
            Book book2 = new Book("Преступление и наказание", 400m, 3, booksCat);
            HardwarePart ram = new HardwarePart("Оперативная память DDR4", 3500m, 6, electronics);
            HardwarePart ssd = new HardwarePart("SSD 512GB", 5200m, 2, electronics);

            warehouse.Add(book1);
            warehouse.Add(book2);
            warehouse.Add(ram);
            warehouse.Add(ssd);

            Console.WriteLine("\n--- Все товары на складе ---");
            foreach (var item in warehouse.GetAllItems())
                Console.WriteLine(item);

            // 2.3. Демонстрация события
            Console.WriteLine("\n--- Демонстрация события низкого остатка ---");
            Console.WriteLine("Уменьшаем количество 'SSD 512GB' до 1 (должно сработать событие):");
            warehouse.UpdateQuantity("SSD 512GB", 1);

            Console.WriteLine("\nУменьшаем количество 'Преступление и наказание' до 0");
            warehouse.UpdateQuantity("Преступление и наказание", 0);

            Console.WriteLine("\nОтписываемся от события и снова уменьшаем 'SSD 512GB' до 0 (событие не должно сработать):");
            warehouse.OnLowStock -= (name, qty) => Console.WriteLine($"⚠️ ВНИМАНИЕ: товар '{name}' почти закончился! Осталось {qty} шт.");
            warehouse.UpdateQuantity("SSD 512GB", 0);

            // 2.4. Аналитика через LINQ
            Console.WriteLine("\n=== Аналитика склада (LINQ) ===");
            Console.WriteLine("Товары с количеством ≤ 3 (порог 3):");
            var lowStock = warehouse.GetLowStockItems(3);
            foreach (var item in lowStock)
                Console.WriteLine($"  {item.Name} – {item.Quantity} шт.");

            Console.WriteLine("\nГруппировка по категориям:");
            var groups = warehouse.GetItemsByCategory();
            foreach (var group in groups)
            {
                Console.WriteLine($"Категория: {group.Key}");
                foreach (var item in group)
                    Console.WriteLine($"  - {item.Name} ({item.Quantity} шт.)");
            }

            Console.WriteLine($"\nОбщая стоимость всех товаров на складе: {warehouse.GetTotalInventoryValue():F2} руб.");

            Console.WriteLine("\nТоп-1 категория по общей стоимости:");
            var topCategories = warehouse.GetTopCategoriesByValue(1);
            foreach (var cat in topCategories)
                Console.WriteLine($"  {cat}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}