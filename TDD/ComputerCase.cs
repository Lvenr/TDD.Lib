using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD
{
    public class ComputerCase
    {
        // 1. Приватные поля
        private readonly List<IComponent> _components = new List<IComponent>();

        // 2. Публичные свойства
        public List<IComponent> Components => _components;

        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;
                foreach (IComponent item in _components)
                {
                    total += item.Price;
                }
                return total;
            }
        }

        // 6. Публичные методы
        public void AddComponent(IComponent component)
        {
            _components.Add(component);
        }

        public string CheckCompatibility()
        {
            Motherboard motherboard = null;
            Processor processor = null;
            PowerSupply powerSupply = null;
            int totalPowerRequired = 0;

            // Ищем нужные детали для проверки и считаем ватты
            foreach (IComponent item in _components)
            {
                if (item is Motherboard mb) motherboard = mb;
                if (item is Processor cpu)
                {
                    processor = cpu;
                    totalPowerRequired += cpu.PowerDraw;
                }
                if (item is VideoCard gpu) totalPowerRequired += gpu.PowerDraw;
                if (item is PowerSupply ps) powerSupply = ps;
            }

            // Проверка 1: Сокеты процессора и материнки
            if (motherboard != null && processor != null)
            {
                if (motherboard.Socket != processor.Socket)
                {
                    return $"❌ ОШИБКА СОВМЕСТИМОСТИ: Процессор ({processor.Socket}) не влезет в материнскую плату ({motherboard.Socket})!";
                }
            }

            // Проверка 2: Хватает ли БП
            if (powerSupply != null)
            {
                if (powerSupply.Wattage < totalPowerRequired)
                {
                    return $"❌ ОШИБКА ПИТАНИЯ: Блок питания на {powerSupply.Wattage}W слишком слабый! Системе нужно минимум {totalPowerRequired}W.";
                }
            }

            return "✅ СБОРКА СОВМЕСТИМА! Компьютер готов к запуску игр.";
        }
    }
}
