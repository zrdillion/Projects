// Zach Dillion
// CMPS 4143
// Program 6: Drawing Tool
// Triangle.cs
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Program6
{
    // Triangle inherits from Shape class
    public class Triangle : Shape
    {
        // Array of three points representing the vertices
        private Point[] points = new Point[3];

        // Default constructor
        public Triangle() : base() { }

        // Parameterized constructor
        public Triangle(Point p1, Point p2, Point p3, bool isMouseDown) : base(isMouseDown, "Triangle")
        {
            points[0] = p1;
            points[1] = p2;
            points[2] = p3;
        }

        // Draw method inherited from the Shape class
        public override void Draw(Graphics g, bool transparent, bool outline)
        {
            // Determining if the triangle is transparent
            int alpha = transparent ? 120 : 255;

            // Initializing a new brush and drawing the triangle
            Brush brush = new SolidBrush(Color.FromArgb(alpha, 255, 0, 0));
            g.FillPolygon(brush, points);
            brush.Dispose();

            // Drawing the shape's outline if the outline option is selected
            if (outline)
            {
                Pen pen = new Pen(Color.Black, 3);
                g.DrawPolygon(pen, points);
                pen.Dispose();
            }
        }

        // HitTest method inherited from the Shape parent
        public override bool HitTest(Point p)
        {
            // Declaring a graphics path and adding the triangle to it
            GraphicsPath path = new GraphicsPath();
            path.AddPolygon(points);
            // Determining if the point is in the triangle
            bool result = path.IsVisible(p);
            path.Dispose();
            return result;
        }

        // Move method inherited from the shape parent
        public override void Move(int dx, int dy, Rectangle panelBounds)
        {
            // Looping through the array of triangle vertices
            for (int i = 0; i < points.Length; i++)
            {
                // Updating the values of the individual vertices
                // As the mouse moves
                Point pt = points[i];
                pt.X += dx;
                pt.Y += dy;
                points[i] = pt;
            }

            // Variables to track the minimum and maximum x & y positions of the triangle
            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;

            // Looping through the points and finding the minimum and maximum positions
            foreach (Point pt in points)
            {
                if (pt.X < minX) minX = pt.X;
                if (pt.Y < minY) minY = pt.Y;
                if (pt.X > maxX) maxX = pt.X;
                if (pt.Y > maxY) maxY = pt.Y;
            }

            // Variable to adjust the x and y positions of the triangle to prevent it 
            // From moving outside of the panel
            int adjustX = 0;
            int adjustY = 0;

            // Checking to make sure the triangle points stay within the bounds of the panel
            // And adjusting the x and y positions to keep it within the panel
            if (minX < panelBounds.Left) adjustX = panelBounds.Left - minX;
            if (minY < panelBounds.Top) adjustY = panelBounds.Top - minY;
            if (maxX > panelBounds.Right) adjustX = panelBounds.Right - maxX;
            if (maxY > panelBounds.Bottom) adjustY = panelBounds.Bottom - maxY;

            // Loop to add the adjusting values to the points to keep the triangle 
            // Within the panel
            for (int i = 0; i < points.Length; i++)
            {
                // Updating the values of the individual vertices
                Point pt = points[i];
                pt.X += adjustX;
                pt.Y += adjustY;
                points[i] = pt;

            }
        }
        // SnapToGrid method inherited from the shape parent
        public override void SnapToGrid(int gridSize)
        {
            // Temporary array to hold the initial values of the triangle
            Point[] pts = points;

            // Finding the minimum x and y positions
            int minX = pts.Min(p => p.X);
            int minY = pts.Min(p => p.Y);

            // Finding the positions of the point after being snapped to grid
            int snappedX = (int)Math.Round(minX / (double)gridSize) * gridSize;
            int snappedY = (int)Math.Round(minY / (double)gridSize) * gridSize;

            // Making sure the triangle stays the same shape when it is snapped
            int dx = snappedX - minX;
            int dy = snappedY - minY;

            // Adding the amount to be moved for each point and adding it
            // Back into the original points array
            // So the triangle snaps to the grid when moved
            for (int i = 0; i < points.Length; i++)
            {
                Point pt = (Point)points[i];
                points[i] = new Point(pt.X + dx, pt.Y + dy);
            }
        }

        // TryFall method inherited from the shape parent
        public override bool TryFall(int dy, Rectangle panelBounds)
        {
            // Temporary array to hold the original points of the triangle
            Point[] pts = points;

            // Finding the max y position of the triangle
            int maxY = pts.Max(p => p.Y);

            // Checking to see if the triangle has reached the bottom of the panel
            if (maxY + dy > panelBounds.Bottom)
            {
                // Updating the points of the triangle to keep it inside the panel
                int adjust = panelBounds.Bottom - maxY;
                for (int i = 0;i < points.Length;i++) 
                {
                    Point pt = (Point)points[i];
                    points[i] = new Point(pt.X, pt.Y + adjust);
                }

                // Stop falling upon reaching the bottom
                return false;
            }

            // Updating the points of the triangle so it falls towards the bottom
            for (int i = 0; i < points.Length; i++)
            {
                Point pt = (Point)points[i];
                points[i] = new Point(pt.X, pt.Y + dy);
            }

            return true;
        }
    }
}
