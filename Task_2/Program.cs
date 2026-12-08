using Task_2;

Form form = new Form();
Color color = new Color();

DotLine dotline = new DotLine();
dotline.Draw(color);
DashDotLine dashDotLine = new DashDotLine();
dashDotLine.Draw(color);

Graphics graphics = new Graphics();
LineStyle style = new LineStyle();
Pen pen = new Pen();

Pentagon pentagon = new Pentagon(graphics, style, pen);
pentagon.Draw(form, color);
Square square = new Square(graphics, style, pen);
square.Draw(form, color);
Triangle triangle = new Triangle(graphics, style, pen);
triangle.Draw(form, color);