using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2
{
    public class Shape
    {
        Graphics graphics;
        LineStyle impelementor;
        Pen pen;

        public Shape(Graphics graphics, LineStyle impelementor, Pen pen)
        {
            this.graphics = graphics;
            this.impelementor = impelementor;
            this.pen = pen;
        }

        public void Draw(Form form, Color color)
        {

        }
    }
}
