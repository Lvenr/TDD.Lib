using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD
{
    public abstract class BaseComponent : IComponent
    {
        // 1. Приватные поля
        private readonly string _title;
        private readonly decimal _price;

        // 2. Публичные свойства
        public string Title => _title;
        public decimal Price => _price;

        // 4. Конструкторы
        protected BaseComponent(string title, decimal price)
        {
            _title = title;
            _price = price;
        }

        // 6. Публичные методы
        public abstract string GetInfo();
    }
}
