using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DrawingToolkit
{
    public class DrawingCanvas : Panel
    {
        private List<DrawingObject> shapes = new();
        private ShapeType currentShapeType = ShapeType.Line;
        private DrawingObject currentShape;

        public DrawingCanvas()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.White;

            this.MouseDown += OnMouseDown;
            this.MouseMove += OnMouseMove;
            this.MouseUp += OnMouseUp;
        }

        public void SetCurrentShapeType(ShapeType shapeType)
        {
            currentShapeType = shapeType;
        }

        public void Clear()
        {
            shapes.Clear(); // Menghapus semua bentuk dari daftar
            Invalidate();   // Memicu ulang rendering kanvas
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            foreach (var shape in shapes)
            {
                shape.Draw(e.Graphics);
            }
        }

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            switch (currentShapeType)
            {
                case ShapeType.Line:
                    currentShape = new Line(e.X, e.Y, e.X, e.Y, Color.Black);
                    break;

                case ShapeType.Circle:
                    currentShape = new Circle(e.X, e.Y, e.X, e.Y, Color.Black);
                    break;

                case ShapeType.Rectangle:
                    currentShape = new Rectangle(e.X, e.Y, e.X, e.Y, Color.Black);
                    break;
            }

            shapes.Add(currentShape);
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (currentShape != null)
            {
                currentShape.X2 = e.X;
                currentShape.Y2 = e.Y;
                Invalidate();
            }
        }

        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            if (currentShape != null)
            {
                currentShape = null;
                Invalidate();
            }
        }
    }
}