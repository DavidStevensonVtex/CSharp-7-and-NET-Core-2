namespace OperatorOverloadingSample
{
    class Program
    {
        static void Main()
        {
            // stuff to demonstrate arithmetic operations
            Vector vect1, vect2, vect3;
            vect1 = new Vector(1.0, 1.5, 2.0);
            vect2 = new Vector(0.0, 0.0, -10.0);

            vect3 = vect1 + vect2;

            Console.WriteLine($"vect1 = {vect1}");
            Console.WriteLine($"vect2 = {vect2}");
            Console.WriteLine($"vect3 = vect1 + vect2 = {vect3}");
            Console.WriteLine($"2 * vect3 = {2 * vect3}");
            Console.WriteLine($"vect3 += vect2 gives {vect3 += vect2}");
            Console.WriteLine($"vect3 = vect1 * 2 gives {vect3 = vect1 * 2}");
            Console.WriteLine($"vect1 * vect3 = {vect1 * vect3}");
        }
    }
}

// Output:
//vect1 = (1, 1.5, 2)
//vect2 = (0, 0, -10)
//vect3 = vect1 + vect2 = (1, 1.5, -8)
//2 * vect3 = (2, 3, -16)
//vect3 += vect2 gives(1, 1.5, -18)
//vect3 = vect1 * 2 gives(2, 3, 4)
//vect1* vect3 = 14.5