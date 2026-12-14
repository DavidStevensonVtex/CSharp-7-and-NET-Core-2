namespace StringFormats
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MoreFormattableString();
        }

        public static void MoreFormattableString()
        {
            int x = 3, y = 4;
            FormattableString s = $"The result of {x} + {y} is {x + y}";
            Console.WriteLine($"format: {s.Format}");
            for (int i = 0; i < s.ArgumentCount; i++)
            {
                Console.WriteLine($"argument {i}: {s.GetArgument(i)}");
            }
        }
        // Output
        //format: The result of {0} + {1} is { 2 }
        //argument 0: 3
        //argument 1: 4
        //argument 2: 7
    }
}
