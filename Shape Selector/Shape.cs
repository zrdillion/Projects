// Zach Dillion
// CMPS 4143
// Program 6: Drawing Tool
// Shape.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Program6
{
    public abstract class Shape
    {
        // Bool value that is set to true if the mouse is manipulating the shape
        private bool isMouseDown;
        private string shapeType;

        // Default constructor
        public Shape() { }

        // Parameterized constructor
        public Shape(bool isMouseDown, string shapeType)
        {
            this.isMouseDown = isMouseDown;
            this.shapeType = shapeType;
        }

        // Draw method to be definde by each shape
        public abstract void Draw(Graphics g, bool transparent, bool outline);
        // HitTest method to be defined by each shape
        public abstract bool HitTest(Point p);
        // Move method to be defined by each shape
        public abstract void Move(int dx, int dy, Rectangle panelBounds);
        // SnapToGrid method to be definded by each shape
        public abstract void SnapToGrid(int gridSize);
        // TryFall method to be defind by each shape
        public abstract bool TryFall(int dy, Rectangle panelBounds);

        // Property for the isMouseDown bool value
        public bool IsMouseDown
        {
            get { return isMouseDown; }
            set { isMouseDown = value; }
        }

        // Property for the shapeType string
        public string ShapeType
        {
            get { return shapeType; }
            set { shapeType = value; }
        }
    }
}
