namespace LambdaExpressions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SimpleDemos();

            string mid = ", middle part,";
            Func<string, string> lambda = param =>
            {
                param += mid;
                param += " and this was added to the string.";
                return param;
            };
            Console.WriteLine(lambda("Start of string"));
            Console.WriteLine();
        }

        static void SimpleDemos()
        {
            Console.WriteLine(nameof(SimpleDemos));
            Func<string, string> oneParam = s => $"change uppercase {s.ToUpper()}";
            Console.WriteLine(oneParam("test"));

            Func<double, double, double> twoParams = (x, y) => x * y;
            Console.WriteLine(twoParams(3, 2));

            Func<double, double, double> twoParamsWithTypes = (double x, double y) => x * y;
            Console.WriteLine(twoParamsWithTypes(4, 2));

            Func<double, double> operations = x => x * 2;
            operations += x => x * x;

            ProcessAndDisplayNumber(operations, 2.0);
            ProcessAndDisplayNumber(operations, 7.94);
            ProcessAndDisplayNumber(operations, 1.414);
            Console.WriteLine();
        }

        static void ProcessAndDisplayNumber(Func<double, double> action, double value)
        {
            double result = action(value);
            Console.WriteLine($"Value is {value}, result of operation is {result}");
        }

    }
}

// Output
//SimpleDemos
//change uppercase TEST
//6
//8
//Value is 2, result of operation is 4
//Value is 7.94, result of operation is 63.043600000000005
//Value is 1.414, result of operation is 1.9993959999999997
//Start of string, middle part, and this was added to the string.
