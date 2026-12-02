namespace DrawingToolkit
{
    public class Circle : DrawingObject
    {
        public Circle(int x1, int y1, int x2, int y2, Color color)
            : base(x1, y1, x2, y2, color) { }

        public override void Draw(Graphics g)
        {
            var width = X2 - X1;
            var height = Y2 - Y1;
            var size = Math.Min(Math.Abs(width), Math.Abs(height));

            using var pen = new Pen(Color);
            g.DrawEllipse(pen, X1, Y1, size, size);
        }
    }
}