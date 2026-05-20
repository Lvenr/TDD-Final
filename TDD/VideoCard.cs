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
        // приватные поля
        private readonly int _powerDraw;

        // публичные свойства
        public int PowerDraw => _powerDraw;

        // конструкторы
        public VideoCard(string title, decimal price, int powerDraw)
            : base(title, price)
        {
            _powerDraw = powerDraw;
        }

        // публичные методы
        public override string GetInfo()
        {
            return $"Видеокарта: {Title} (Потребление: {_powerDraw}W) — {Price} руб.";
        }
    }
}
