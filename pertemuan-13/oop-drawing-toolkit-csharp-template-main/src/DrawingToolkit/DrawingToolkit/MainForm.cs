using System;
using System.Drawing;
using System.Windows.Forms;

namespace DrawingToolkit
{
    public class MainForm : Form
    {
        private Button clearButton, lineButton, circleButton, rectangleButton;
        private FlowLayoutPanel toolbarPanel;

        private DrawingCanvas canvas; // Instance untuk DrawingCanvas

        public MainForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Drawing Toolkit";
            this.Size = new Size(600, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            toolbarPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.LightBlue,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(5)
            };

            clearButton = new Button { Text = "Clear", Width = 100 };
            lineButton = new Button { Text = "Line", Width = 100 };
            circleButton = new Button { Text = "Circle", Width = 100 };
            rectangleButton = new Button { Text = "Rectangle", Width = 100 };

            toolbarPanel.Controls.Add(clearButton);
            toolbarPanel.Controls.Add(lineButton);
            toolbarPanel.Controls.Add(circleButton);
            toolbarPanel.Controls.Add(rectangleButton);

            this.Controls.Add(toolbarPanel);

            // Canvas
            canvas = new DrawingCanvas
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            this.Controls.Add(canvas);
            lineButton.Click += (s, e) => canvas.SetCurrentShapeType(ShapeType.Line);
            circleButton.Click += (s, e) => canvas.SetCurrentShapeType(ShapeType.Circle);
            rectangleButton.Click += (s, e) => canvas.SetCurrentShapeType(ShapeType.Rectangle);

            // Event Handlers
            clearButton.Click += (s, e) => canvas.Clear();
        }
    }
}