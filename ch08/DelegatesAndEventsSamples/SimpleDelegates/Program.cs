using System.Net.NetworkInformation;

namespace Wrox.ProCSharp.Delegates
{
    //delegate double DoubleOp(double x);

    class Program
    {
        static void Main()
        {
            Func<double, double> [] operations =
            {
                MathOperations.MultiplyByTwo,
                MathOperations.Square
            };

            for (int i = 0; i < operations.Length; i++)
            {
                Console.WriteLine($"Using operation: {operations[i].Method.Name}");
                //Console.WriteLine($"Using operations[{i}]:");
                ProcessAndDisplayNumber(operations[i], 2.0);
                ProcessAndDisplayNumber(operations[i], 7.94);
                ProcessAndDisplayNumber(operations[i], 1.414);
                Console.WriteLine();
            }
        }

        static void ProcessAndDisplayNumber(Func<double, double> action, double value) =>
            Console.WriteLine($"Value is {value}, result of operation is {action(value)}");
    }
}

// Output
//Using operation: MultiplyByTwo
//Value is 2, result of operation is 4
//Value is 7.94, result of operation is 15.88
//Value is 1.414, result of operation is 2.828

//Using operation: Square
//Value is 2, result of operation is 4
//Value is 7.94, result of operation is 63.043600000000005
//Value is 1.414, result of operation is 1.9993959999999997