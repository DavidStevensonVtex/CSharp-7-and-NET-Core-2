using System.Xml;

namespace PassingByValueAndReference
{
    public /* class */ struct A
    {
        public int X { get; set; }
    }

    class Program
    {
        public static void ChangeA(ref A a)
        {
            a.X = 2;
        }

        static void Main()
        {
            A a1 = new A { X = 1 };
            ChangeA(ref a1);
            Console.WriteLine($"a1.X: {a1.X}");
            Console.ReadLine();
        }
    }
}

// Output using class: a1.X: 2 (X is changed because classes are passed by reference)
// Output using struct: a1.X: 1 (Because structs are passed by value, X is only changed in the temporary copy passed to the Change method)
// Output using struct and ref parameter: public static void ChangeA(ref A a) and ChangeA(ref a1): a1.X: 2
