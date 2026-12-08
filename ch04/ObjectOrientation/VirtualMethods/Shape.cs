using static System.Console;

namespace VirtualMethods
{
    public class Position
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class Size
    {
        public int Width { get; set; }
        public int Height { get; set; }
   }

    public abstract class Shape
    {
        public Position Position { get; } = new Position();
        public Size Size { get; } = new Size();
    }
}