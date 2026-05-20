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
        // приватные поля
        private readonly List<IComponent> _components = new List<IComponent>();

        // публичные свойства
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

        // публичные методы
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

            // ищем детали для проверки и подсчет ватт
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

            //  тест сокета процессора и материнки
            if (motherboard != null && processor != null)
            {
                if (motherboard.Socket != processor.Socket)
                {
                    return $"несовместимость: Процессор ({processor.Socket}) не влезет в материнскую плату ({motherboard.Socket})";
                }
            }

            // тест 2 хватает ли БП
            if (powerSupply != null)
            {
                if (powerSupply.Wattage < totalPowerRequired)
                {
                    return $"слабый БП: Блок питания на {powerSupply.Wattage}W слишком слабый. Системе нужно минимум {totalPowerRequired}W";
                }
            }

            return "Сборка совместима. Компьютер готов к запуску игр";
        }
    }
}
