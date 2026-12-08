using System;

namespace VirtualMethods
{
    public class Rectangle : Shape
    {
        public override void Draw() =>
            Console.WriteLine($"Rectangle with {Position} and {Size}");

        public override void Move(Position newPosition)
        {
            Console.Write("Rectangle ");
            base.Move(newPosition);
        }
    }

    public class Ellipse : Shape
    {
        public Ellipse()
            : base() { }

        // Hide a method for versioning issues.
        new public void Move(Position newPosition)
        {
            Position.X = newPosition.X;
            Position.Y = newPosition.Y;
        }
    }
}