using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD
{
    public class PowerSupply : BaseComponent
    {
        // приватные поля
        private readonly int _wattage;

        // публичные свойства
        public int Wattage => _wattage;

        // конструкторы
        public PowerSupply(string title, decimal price, int wattage)
            : base(title, price)
        {
            _wattage = wattage;
        }

        // публичные методы
        public override string GetInfo()
        {
            return $"Блок питания: {Title} [Мощность: {_wattage}W] — {Price} руб.";
        }
    }

}
