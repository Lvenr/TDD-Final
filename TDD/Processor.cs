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
        // приватные поля
        private readonly string _socket;
        private readonly int _powerDraw;

        // публичные свойства
        public string Socket => _socket;
        public int PowerDraw => _powerDraw;

        // конструкторы
        public Processor(string title, decimal price, string socket, int powerDraw)
            : base(title, price)
        {
            _socket = socket;
            _powerDraw = powerDraw;
        }

        // публичные методы
        public override string GetInfo()
        {
            return $"Процессор: {Title} [Сокет: {_socket}, Потребление: {_powerDraw}W] — {Price} руб.";
        }
    }
}
