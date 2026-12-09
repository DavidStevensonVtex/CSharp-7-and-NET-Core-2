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

            IDisplay<Shape> shapeDisplay = new ShapeDisplay();
            IDisplay<Rectangle> rectangleDisplay = shapeDisplay;
            rectangleDisplay.Show(rectangles[0]);
        }
    }
}

// Output:
//Width: 5, Height: 2
//Width: 7, Height: 3
//Width: 2.9, Height: 4.5
//Rectangle Width: 5, Height: 2