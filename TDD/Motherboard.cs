using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD
{
    public class Motherboard : BaseComponent
    {
        // 1. Приватные поля
        private readonly string _socket;

        // 2. Публичные свойства
        public string Socket => _socket;

        // 4. Конструкторы
        public Motherboard(string title, decimal price, string socket)
            : base(title, price)
        {
            _socket = socket;
        }

        // 6. Публичные методы
        public override string GetInfo()
        {
            return $"Материнская плата: {Title} [Сокет: {_socket}] — {Price} руб.";
        }
    }
}
