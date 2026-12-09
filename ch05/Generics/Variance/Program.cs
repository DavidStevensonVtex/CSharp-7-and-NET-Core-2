using Wrox.ProCSharp.Generics;

namespace Variance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IIndex<Rectangle> rectangles = RectangleCollection.GetRectangles();
            IIndex<Shape> shapes = rectangles;
            for ( int i = 0; i < shapes.Count; i++)
            {
                Console.WriteLine(shapes[i]);
            }
        }
    }
}

// Output
// Width: 5, Height: 2
// Width: 7, Height: 3
// Width: 2.9, Height: 4.5