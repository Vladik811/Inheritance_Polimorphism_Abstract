using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public class DotLine : LineStyle
    {
        public DotLine() : base() { }
        public void Draw(Color color)
        {
            Console.WriteLine("..................");
        }
    }
}
