// Zach Dillion
// CMPS 4143
// Program 6: Drawing Tool
// Circle.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Program6
{
    // Circle class inherits from shape
    public class Circle : Shape
    {
        // Rectangle that represents the bounds of the circle
        private Rectangle bounds;

        // Default constructor
        public Circle() : base() { }

        // Parameterized constructor
        public Circle(Rectangle bounds, bool isMouseDown) : base(isMouseDown, "Circle")
        {
            this.bounds = bounds;
        }

        // Draw method inherited from Shape parent
        public override void Draw(Graphics g, bool transparent, bool outline)
        {
            // Determining if the circle is transparent or not
            int alpha = transparent ? 120 : 255;

            // Declaring a new brush and drawing the circle
            Brush brush = new SolidBrush(Color.FromArgb(alpha, 255, 0, 0));
            g.FillEllipse(brush, bounds);
            brush.Dispose();

            // Drawing the shape's outline if the outline option is selected
            if (outline)
            {
                Pen pen = new Pen(Color.Black, 3);
                g.DrawEllipse(pen, bounds);
                pen.Dispose();
            }
        }

        // HitTest method inherited from the Shape parent
        public override bool HitTest(Point p)
        {
            // Determining if the bounding rectangle contains the point
            return bounds.Contains(p);
        }

        // Move method inherited from the Shape parent
        public override void Move(int dx, int dy, Rectangle panelBounds)
        {
            // Updating the positions as the mouse moves
            bounds.X += dx;
            bounds.Y += dy;

            // Making sure the circle stays within the bound of the panel
            if (bounds.Left < panelBounds.Left) bounds.X = panelBounds.Left;
            if (bounds.Top < panelBounds.Top) bounds.Y = panelBounds.Top;
            if (bounds.Right > panelBounds.Right) bounds.X = panelBounds.Right - bounds.Width;
            if (bounds.Bottom > panelBounds.Bottom) bounds.Y = panelBounds.Bottom - bounds.Height;
        }

        // SnapToGrid method inherited from the shape parent
        public override void SnapToGrid(int gridSize)
        {
            // Moving the circle to snap to the grid
            bounds.X = (int)Math.Round(bounds.X / (double)gridSize) * gridSize;
            bounds.Y = (int)Math.Round(bounds.Y / (double)gridSize) * gridSize;
        }

        // TryFall method inherited from the shape parent
        public override bool TryFall(int dy, Rectangle panelBounds)
        {
            // Finding the new position for the circle
            int newY = bounds.Y + dy;

            // Making sure the circle hasn't yet reached the bottomn
            // And stopping the falling aniimation when it does
            if (newY + bounds.Height > panelBounds.Bottom)
            {
                bounds.Y = panelBounds.Bottom - bounds.Height;
                return false;
            }

            // Moving the circle down to make it fall
            bounds.Y = newY;
            return true;
        }
    }
}
