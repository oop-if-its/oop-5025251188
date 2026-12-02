namespace DrawingToolkit
{
    public class Rectangle : DrawingObject
    {
        public Rectangle(int x1, int y1, int x2, int y2, Color color)
            : base(x1, y1, x2, y2, color) { }

        public override void Draw(Graphics g)
        {
            var left = Math.Min(X1, X2);
            var top = Math.Min(Y1, Y2);
            var width = Math.Abs(X2 - X1);
            var height = Math.Abs(Y2 - Y1);

            using var pen = new Pen(Color);
            g.DrawRectangle(pen, left, top, width, height);
        }
    }
}