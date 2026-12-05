using System.Net;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VariableScopeSample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int j = 20;
            for (int i = 0; i < 10; i++)
            {
                int j = 30;     // Can't do this - j is still in scope
                Console.WriteLine(j + i);
            }
        }
    }
}

//error CS0136: A local or parameter named 'j' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter
//warning CS0219: The variable 'j' is assigned but its value is never used