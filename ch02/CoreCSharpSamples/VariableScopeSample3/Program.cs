namespace VariableScopeSample3
{
    internal class Program
    {
        static int j = 20;
        static void Main(string[] args)
        {
            int j = 30;
            Console.WriteLine(j);   // Prints 30
            Console.WriteLine(Program.j);   // Prints 20
        }
    }
}
