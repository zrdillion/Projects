// Zach Dillion
// CMPS 4143
// Program 6: Drawing Tool
// Quad.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Program6
{
    // Quad inherits from shape
    public class Quad : Shape
    {
        // Rectangle value that is to be drawn
        private Rectangle rect;

        // Default constructor
        public Quad() : base() { }

        // Parameterized constructor
        public Quad(Rectangle rect, bool isMouseDown) : base(isMouseDown, "Rectangle")
        {
            this.rect = rect;
        }

        // Draw method inherited from shape parent
        public override void Draw(Graphics g, bool transparent, bool outline)
        {
            // Determining if the shape is to be transparent or not
            // Since the shape will turn transparent when being dragged
            int alpha = transparent ? 120 : 255;

            // Declaring new brush object and drawing the rectangle
            Brush brush = new SolidBrush(Color.FromArgb(alpha, 255, 0, 0));
            g.FillRectangle(brush, rect);
            brush.Dispose();

            // Drawing the shape's outline if the outline option is selected
            if (outline)
            {
                Pen pen = new Pen(Color.Black, 3);
                g.DrawRectangle(pen, rect);
                pen.Dispose();
            }
        }

        // HitTest method inherited from the shape parent
        public override bool HitTest(Point p)
        {
            // Determining if the rectangle contains the point
            return rect.Contains(p);
        }

        // Move method inherited from the shape parent
        public override void Move(int dx, int dy, Rectangle panelBounds)
        {
            // Updating the location of the rectangle as it moves
            rect.X += dx; 
            rect.Y += dy;

            // Making sure the rectangle stays within the bounds of the panel
            if(rect.Left < panelBounds.Left) rect.X = panelBounds.Left;
            if(rect.Top < panelBounds.Top) rect.Y = panelBounds.Top;
            if(rect.Right > panelBounds.Right) rect.X = panelBounds.Right - rect.Width;
            if(rect.Bottom > panelBounds.Bottom) rect.Y = panelBounds.Bottom - rect.Height;
        }

        // SnapToGrid method inherited from the shape parent
        public override void SnapToGrid(int gridSize)
        {
            // Moving the rectangle so it snaps to the nearest
            // 20 pixel grid
            rect.X = (int)Math.Round(rect.X / (double)gridSize) * gridSize;
            rect.Y = (int)Math.Round(rect.Y / (double)gridSize) * gridSize;
        }

        // TryFall method inherited from the shape parent
        public override bool TryFall(int dy, Rectangle panelBounds)
        {
            // Finding the new posiion for the rectangle
            int newY = rect.Y + dy;

            // Making sure the rectangle hasn't yet reached the bottom
            // Stopping the fall if it has
            if (newY + rect.Height > panelBounds.Bottom)
            {
                rect.Y = panelBounds.Bottom - rect.Height;
                return false;
            }

            // Moving the rectangle down towards the bottom
            rect.Y = newY;
            return true;
        }
    }
}
