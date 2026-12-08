using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public class DashDotLine : LineStyle
    {
        public DashDotLine() : base() { }
        public void Draw(Color color)
        {
            Console.WriteLine("------------------");
        }
    }
}
