using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD
{
    public class PowerSupply : BaseComponent
    {
        // 1. Приватные поля
        private readonly int _wattage;

        // 2. Публичные свойства
        public int Wattage => _wattage;

        // 4. Конструкторы
        public PowerSupply(string title, decimal price, int wattage)
            : base(title, price)
        {
            _wattage = wattage;
        }

        // 6. Публичные методы
        public override string GetInfo()
        {
            return $"Блок питания: {Title} [Мощность: {_wattage}W] — {Price} руб.";
        }
    }

}
