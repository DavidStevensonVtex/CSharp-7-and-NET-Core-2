namespace MathSample
{
    public class Math
    {
        public int Value { get; set; }
        public int GetSquare() => Value * Value;
        public static int GetSquareOf(int x) => x * x;
        public static double GetPi() => 3.14159;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Try calling some static functions
            Console.WriteLine($"Pi is {Math.GetPi()}");
            int x = Math.GetSquareOf(5);
            Console.WriteLine($"Square of 5 is {x}");
            // Instantiate a Math object
            var math = new Math();  // Instantiate areference type
            // Call instance members
            math.Value = 30;
            Console.WriteLine($"Value field of math variable contains {math.Value}");
            Console.WriteLine($"Square of 30 is {math.GetSquare()}");
        }
    }
}

// Output
// Pi is 3.14159
// Square of 5 is 25
// Value field of math variable contains 30
// Square of 30 is 900