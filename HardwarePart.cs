using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace _23._05._2026
{
    public class HardwarePart : IInventoryItem
    {
        private string name;
        private decimal price;
        private int quantity;
        private CategoryInfo category;

        public HardwarePart(string name, decimal price, int quantity, CategoryInfo category)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Ошибка: название детали не может быть пустым. Установлено 'Unknown Part'");
                this.name = "Unknown Part";
            }
            else this.name = name;

            if (price < 0)
            {
                Console.WriteLine("Ошибка: цена не может быть отрицательной. Установлена 0");
                this.price = 0;
            }
            else this.price = price;

            if (quantity < 0)
            {
                Console.WriteLine("Ошибка: количество не может быть отрицательным. Установлено 0");
                this.quantity = 0;
            }
            else this.quantity = quantity;

            this.category = category;
        }

        public string Name => name;
        public decimal Price => price;
        public int Quantity { get => quantity; set => quantity = value; }
        public CategoryInfo Category => category;

        public override string ToString() => $"Деталь: {Name}, Цена: {Price}, Кол-во: {Quantity}, Категория: {Category}";
    }
}