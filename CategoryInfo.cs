using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;


namespace _23._05._2026
{

   
    /// Категория товара (например, «Электроника» или «Книги»).
    /// Сделано структурой, а не классом, потому что:
    /// 1. Категория — это просто набор данных (название и код), который не меняется.
    /// 2. Когда мы передаём категорию в другой метод, копируются сами данные, а не ссылка.
    ///    Это безопасно — изменения в копии не повлияют на оригинал.
    /// 3. Структура не требует лишней памяти в куче (хранится там, где используется).
    /// 4. Нам не нужно наследовать категорию, поэтому структура подходит идеально.
   

    public readonly struct CategoryInfo
    {
        public string Name { get; }
        public string Code { get; }

        public CategoryInfo(string name, string code)
        {
            Name = name;
            Code = code;
        }

        public override string ToString() => $"{Name} ({Code})";
    }
}