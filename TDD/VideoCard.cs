using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD
{
    public class VideoCard : BaseComponent
    {
        // 1. Приватные поля
        private readonly int _powerDraw;

        // 2. Публичные свойства
        public int PowerDraw => _powerDraw;

        // 4. Конструкторы
        public VideoCard(string title, decimal price, int powerDraw)
            : base(title, price)
        {
            _powerDraw = powerDraw;
        }

        // 6. Публичные методы
        public override string GetInfo()
        {
            return $"Видеокарта: {Title} [Потребление: {_powerDraw}W] — {Price} руб.";
        }
    }
}
