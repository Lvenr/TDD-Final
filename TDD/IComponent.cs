using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDD
{
    public interface IComponent
    {
        public string Title { get; }
        public decimal Price { get; }

        public string GetInfo();
    }
}
