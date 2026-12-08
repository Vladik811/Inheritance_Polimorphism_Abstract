using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public class Triangle : Shape
    {
        public Triangle(Graphics graphics, LineStyle impelementor, Pen pen) : base(graphics, impelementor, pen) { }
        public void Draw(Form form, Color color)
        {
            Console.WriteLine("Triangle drawed");
        }
    }
}
