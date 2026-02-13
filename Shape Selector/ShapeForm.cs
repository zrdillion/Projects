// Zach Dillion
// CMPS 4143
// Program 6: Drawing Tool
// ShapeForm.cs
using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace Program6
{
    public partial class ShapeForm : Form
    {
        // Holds the last position of the mouse
        private Point lastMousePos;
        // Declaring the graphics object
        private Graphics g;
        // Arraylist to hold the shape objects
        private ArrayList shapes = new ArrayList();
        // Temporary shape object that holds the current shape being interacted with
        private Shape currentShape = null;
        private Shape fallingShape = null;

        private Timer gravityTimer;

        // Method to handle the radio buttons that control which shape
        // The user can interact with
        private string SelectedShape()
        {
            if (squareButton.Checked) return "Rectangle";
            if (circleButton.Checked) return "Circle";
            if (triangleButton.Checked) return "Triangle";
            return null;
        }

        public ShapeForm()
        {
            // Double buffering enabled for less flickering
            this.DoubleBuffered = true;
            InitializeComponent();
            gravityTimer = new Timer();
            gravityTimer.Interval = 30; // falls ~33 times/sec
            gravityTimer.Tick += GravityTimer_Tick;
            gravityTimer.Start();
            // Adding the shapes to the shapes arraylist
            shapes.Add(new Quad(new Rectangle(320, 180, 40, 40), false));
            shapes.Add(new Circle(new Rectangle(230, 90, 40, 40), false));
            shapes.Add(new Triangle(
                new Point(540, 130),
                new Point(500, 130),
                new Point(520, 90), false));
        }

        // Paint method for the panel to draw the shapes
        private void shapePanel_Paint(object sender, PaintEventArgs e)
        {
            bool outlineShape;
            // Looping through the shapes list and drawing every shape
            foreach (Shape s in shapes)
            {
                // Checking if the shape is to be outlined before drawing it
                outlineShape = outlineCheckBox.Checked && s == currentShape;
                s.Draw(e.Graphics, s.IsMouseDown, outlineShape);
            }
        }

        // Event handler for when the user presses the mouse button down
        private void shapePanel_MouseDown(object sender, MouseEventArgs e)
        {
            // Calling selectedShape to determine which radio button is selected
            string selected = SelectedShape();
            if (selected == null) return;

            // Looping through the shapes list and performing the hit test
            // On each shape using the mouse's location to determine if a 
            // Shape is being clicked on
            foreach (Shape s in shapes)
            {
                if (s.ShapeType == selected && s.HitTest(e.Location))
                {
                    currentShape = s;
                    s.IsMouseDown = true;
                    lastMousePos = e.Location;
                    shapePanel.Invalidate();
                    break;
                }
            }
        }

        // Event handler for when the user moves the mouse
        private void shapePanel_MouseMove(object sender, MouseEventArgs e)
        {
            // Moving the shape along with the mouse only if it is clicked on
            if (currentShape != null)
            {
                int dx = e.X - lastMousePos.X;
                int dy = e.Y - lastMousePos.Y;
                currentShape.Move(dx, dy, shapePanel.ClientRectangle);
                lastMousePos = e.Location;
                shapePanel.Invalidate();
            }
        }

        // Event handler for when the user releases the mouse button
        private void shapePanel_MouseUp(object sender, MouseEventArgs e)
        {
            // Sets the currentShape temp object to empty and repaints the scene normally
            if (currentShape != null)
            {
                currentShape.IsMouseDown = false;

                if (snapCheckBox.Checked)
                    currentShape.SnapToGrid(20);

                if (gravityCheckBox.Checked)
                    fallingShape = currentShape;
            }
            currentShape = null;
            shapePanel.Invalidate();
        }

        // Event handler for the gravity timer tick
        private void GravityTimer_Tick(object sender, EventArgs e)
        {
            // Does nothing if the gravity check boz isn't selected
            if (!gravityCheckBox.Checked || fallingShape == null) 
                return;

            // Speed at which the shapes fall to the bottom
            const int fallSpeed = 5;

            // The shape will try to fall as long as it does not reach the bottom
            // Of the panel
            if (!fallingShape.TryFall(fallSpeed, shapePanel.ClientRectangle))
            {
                fallingShape = null;
            }

            shapePanel.Invalidate();
        }
    }
}
