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
        // приватные поля
        private readonly string _title;
        private readonly decimal _price;

        // публичные свойства
        public string Title => _title;
        public decimal Price => _price;

        // конструкторы
        protected BaseComponent(string title, decimal price)
        {
            _title = title;
            _price = price;
        }

        // публичные методы
        public abstract string GetInfo();
    }
}
