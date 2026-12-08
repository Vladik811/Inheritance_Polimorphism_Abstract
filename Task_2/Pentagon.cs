using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public class Pentagon : Shape
    {
        public Pentagon(Graphics graphics, LineStyle impelementor, Pen pen) : base(graphics, impelementor, pen) { }
        public void Draw(Form form, Color color)
        {
            Console.WriteLine("Pentagon drawed");
        }
    }
}
