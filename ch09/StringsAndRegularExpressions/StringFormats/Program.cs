using System.Globalization;

namespace StringFormats
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MoreFormattableString();
            FormattedStringDemo();
            DateAndNumbers();
            UseCustomIFormattable();
            Console.ReadLine();
        }

        static void UseCustomIFormattable()
        {
            Console.WriteLine("\nUseCustomIFormattable");
            var p1 = new Person("Stephanie", "Nagel");
            Console.WriteLine(p1.ToString("F"));
            Console.WriteLine($"{p1:F}");
        }
        // Output
        //UseCustomIFormattable
        //Stephanie
        //Stephanie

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

        public static void FormattedStringDemo()
        {
            DateTime today = DateTime.Today;

            string s = "Hello";
            Console.WriteLine($"{{s}} displays the value of s: {s}");

            string formatString = $"{s}, {{0}}";
            string s2 = "World";

            Console.WriteLine(formatString, s2);
            Console.WriteLine($"{today:D}");

            var day = new DateTime(2025, 2, 14);
            Console.WriteLine($"{day:d}");
            Console.WriteLine(Invariant($"{day:d}"));

            string a1 = "a";
            int a2 = 3;
            double a3 = 3.4;
            ShowDetails($"a1: {a1} a2: {a2} a3: {a3}");
        }
        // Output:
        //{s} displays the value of s: Hello
        //Hello, World
        //Monday, December 14, 2026
        //2/14/2025
        //02/14/2025
        //argument count: 3
        //format: a1: {0}
        //a2: { 1}
        //a3: { 2}
        //Argument 0: a
        //Argument 1: 3
        //Argument 2: 3.4

        public static string Invariant(FormattableString s) =>
            s.ToString(CultureInfo.InvariantCulture);


        public static void ShowDetails(FormattableString s)
        {
            Console.WriteLine($"argument count: {s.ArgumentCount}");
            Console.WriteLine($"format: {s.Format}");
            for (int i = 0; i < s.ArgumentCount; i++)
            {
                Console.WriteLine($"Argument {i}: {s.GetArgument(i)}");
            }
        }

        public static void DateAndNumbers()
        {
            Console.WriteLine("\nDateAndNumbers");
            var now = new DateTime(2025, 2, 1);
            Console.WriteLine($"{now:D}");
            Console.WriteLine($"{now:d}");
            Console.WriteLine($"{now:dd-MMM-yyyy}");

            int i = 2477;
            Console.WriteLine($"{i:n} {i:e} {i:x} {i:c}");
            double d = 3.1415;
            Console.WriteLine($"{d:###.###}");
            Console.WriteLine($"{d:000.000}");
            Console.WriteLine($"{i:n2}");
        }
        // Output:
        //DateAndNumbers
        //Saturday, February 1, 2025
        //2/1/2025
        //01-Feb-2025
        //2,477.00 2.477000e+003 9ad $2,477.00
        //3.142
        //003.142
        //2,477.00
    }
}
