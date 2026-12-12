namespace MulticastDelegates
{
    class Program
    {
        static void Main()
        {
            Action<double> operations = MathOperations.MultiplyByTwo;
            operations += MathOperations.Square;

            ProcessAndDisplayNumber(operations, 2.0);
            ProcessAndDisplayNumber(operations, 7.94);
            ProcessAndDisplayNumber(operations, 1.414);
            Console.WriteLine();
        }

        static void ProcessAndDisplayNumber(Action<double> action, double value)
        {
            Console.WriteLine();
            Console.WriteLine($"ProcessAndDisplayNumber called with value = {value}");
            action(value);
        }
    }
}

// Output
//ProcessAndDisplayNumber called with value = 2
//Multiplying by 2: 2 gives 4
//Squaring: 2 gives 4

//ProcessAndDisplayNumber called with value = 7.94
//Multiplying by 2: 7.94 gives 15.88
//Squaring: 7.94 gives 63.043600000000005

//ProcessAndDisplayNumber called with value = 1.414
//Multiplying by 2: 1.414 gives 2.828
//Squaring: 1.414 gives 1.9993959999999997