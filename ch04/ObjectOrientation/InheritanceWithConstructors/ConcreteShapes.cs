using System;

namespace InheritanceWithConstructors
{
    public class Rectangle : Shape
    {
        public Rectangle() : base(0, 0, 0, 0) { }

        public Rectangle(int width, int height, int x, int y) :
            base(width, height, x, y)
        {
        }
    }

    public class Ellipse : Shape
    {
        public Ellipse(int width, int height, int x, int y) :
            base(width, height, x, y)
        {
        }
    }
}