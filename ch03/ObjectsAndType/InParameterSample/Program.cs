namespace InParameterSample
{
    class Program
    {
        static void Main(string[] args)
        {
            AValueType vt = new AValueType { Data = 42 };
            CantChange(vt);
            int dt = 42;
            CantChange(dt);
        }

        static void CantChange(in AValueType a)
        {
            // a.Data = 43;  // does not compile - Cannot assign to a member of variable 'a' or use it as the right hand side of a ref assignment because it is a readonly variable
            Console.WriteLine( $"CantChange: {a.Data}");
        }

        static void CantChange(in int x)
        {
            // x = 43; // does not compile - Cannot assign to variable 'x' or use it as the right hand side of a ref assignment because it is a readonly variable
        }
    }
}
