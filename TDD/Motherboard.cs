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
        // приватные поля
        private readonly string _socket;

        // публичные свойства
        public string Socket => _socket;

        // конструкторы
        public Motherboard(string title, decimal price, string socket)
            : base(title, price)
        {
            _socket = socket;
        }

        // публичные методы
        public override string GetInfo()
        {
            return $"Материнская плата: {Title} [Сокет: {_socket}] — {Price} руб.";
        }
    }
}
