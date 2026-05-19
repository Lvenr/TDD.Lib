using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD
{
    public class Processor : BaseComponent
    {
        // 1. Приватные поля
        private readonly string _socket;
        private readonly int _powerDraw;

        // 2. Публичные свойства
        public string Socket => _socket;
        public int PowerDraw => _powerDraw;

        // 4. Конструкторы
        public Processor(string title, decimal price, string socket, int powerDraw)
            : base(title, price)
        {
            _socket = socket;
            _powerDraw = powerDraw;
        }

        // 6. Публичные методы
        public override string GetInfo()
        {
            return $"Процессор: {Title} [Сокет: {_socket}, Потребление: {_powerDraw}W] — {Price} руб.";
        }
    }
}
