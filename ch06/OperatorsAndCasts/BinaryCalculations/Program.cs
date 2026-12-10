using System.Net;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BinaryCalculations
{
    class Program
    {
        static void Main()
        {
            SimpleCalculations();
            ShiftingBits();
            SignedNumbers();
        }

        private static void SignedNumbers()
        {
            Console.WriteLine(nameof(SignedNumbers));

            void DisplayNumber(string title, int x) =>
                Console.WriteLine($"{title,-11} bin: {x.ToBinaryString().AddSeparators()}, dec: {x}, hex: {x:X}");

            int maxNumber = int.MaxValue;
            DisplayNumber("max int", maxNumber);
            for (int i = 0; i < 3; i++)
            {
                maxNumber++;
                DisplayNumber($"added {i + 1}", maxNumber);
            }
            Console.WriteLine();

            int zero = 0;
            DisplayNumber("zero", zero);
            for (int i = 0; i < 3; i++)
            {
                zero--;
                DisplayNumber($"subtracted {i + 1}", zero);
            }
            Console.WriteLine();

            int minNumber = int.MinValue;
            DisplayNumber("min number", minNumber);
            for (int i = 0; i < 3; i++)
            {
                minNumber++;
                DisplayNumber($"added {i + 1}", minNumber);
            }
            Console.WriteLine();
        }

        static void SimpleCalculations()
        {
            Console.WriteLine(nameof(SimpleCalculations));
            uint binary1 = 0b1111_0000_1100_0011_1110_0001_0001_1000;
            uint binary2 = 0b0000_1111_1100_0011_0101_1010_1110_0111;
            uint binaryAnd = binary1 & binary2;
            DisplayBits("AND", binaryAnd, binary1, binary2);
            uint binaryOR = binary1 | binary2;
            DisplayBits("OR", binaryOR, binary1, binary2);
            uint binaryXOR = binary1 ^ binary2;
            DisplayBits("XOR", binaryXOR, binary1, binary2);
            uint reverse1 = ~binary1;
            DisplayBits("NOT", reverse1, binary1);
            Console.WriteLine();
        }
        static void DisplayBits(string title, uint result, uint left, uint? right = null)
        {
            Console.WriteLine(title);
            Console.WriteLine(left.ToBinaryString().AddSeparators());
            if (right.HasValue)
            {
                Console.WriteLine(right.Value.ToBinaryString().AddSeparators());
            }
            Console.WriteLine(result.ToBinaryString().AddSeparators());
            Console.WriteLine();
        }

        static void ShiftingBits()
        {
            Console.WriteLine(nameof(ShiftingBits));
            ushort s1 = 0b01;
            for (int i = 0; i < 16; i++)
            {
                Console.WriteLine($"{s1.ToBinaryString()} {s1} hex: {s1:X}");
                s1 = (ushort)(s1 << 1);
            }
            Console.WriteLine();
        }
    }
}

// Output
//SimpleCalculations
//AND
//1111_0000_1100_0011_1110_0001_0001_1000
//0000_1111_1100_0011_0101_1010_1110_0111
//0000_0000_1100_0011_0100_0000_0000_0000

//OR
//1111_0000_1100_0011_1110_0001_0001_1000
//0000_1111_1100_0011_0101_1010_1110_0111
//1111_1111_1100_0011_1111_1011_1111_1111

//XOR
//1111_0000_1100_0011_1110_0001_0001_1000
//0000_1111_1100_0011_0101_1010_1110_0111
//1111_1111_0000_0000_1011_1011_1111_1111

//NOT
//1111_0000_1100_0011_1110_0001_0001_1000
//0000_1111_0011_1100_0001_1110_1110_0111


//ShiftingBits
//0000000000000001 1 hex: 1
//0000000000000010 2 hex: 2
//0000000000000100 4 hex: 4
//0000000000001000 8 hex: 8
//0000000000010000 16 hex: 10
//0000000000100000 32 hex: 20
//0000000001000000 64 hex: 40
//0000000010000000 128 hex: 80
//0000000100000000 256 hex: 100
//0000001000000000 512 hex: 200
//0000010000000000 1024 hex: 400
//0000100000000000 2048 hex: 800
//0001000000000000 4096 hex: 1000
//0010000000000000 8192 hex: 2000
//0100000000000000 16384 hex: 4000
//1000000000000000 32768 hex: 8000

//SignedNumbers
//max int     bin: 0111_1111_1111_1111_1111_1111_1111_1111, dec: 2147483647, hex: 7FFFFFFF
//added 1     bin: 1000_0000_0000_0000_0000_0000_0000_0000, dec: -2147483648, hex: 80000000
//added 2     bin: 1000_0000_0000_0000_0000_0000_0000_0001, dec: -2147483647, hex: 80000001
//added 3     bin: 1000_0000_0000_0000_0000_0000_0000_0010, dec: -2147483646, hex: 80000002

//zero bin: 0000_0000_0000_0000_0000_0000_0000_0000, dec: 0, hex: 0
//subtracted 1 bin: 1111_1111_1111_1111_1111_1111_1111_1111, dec: -1, hex: FFFFFFFF
//subtracted 2 bin: 1111_1111_1111_1111_1111_1111_1111_1110, dec: -2, hex: FFFFFFFE
//subtracted 3 bin: 1111_1111_1111_1111_1111_1111_1111_1101, dec: -3, hex: FFFFFFFD

//min number bin: 1000_0000_0000_0000_0000_0000_0000_0000, dec: -2147483648, hex: 80000000
//added 1     bin: 1000_0000_0000_0000_0000_0000_0000_0001, dec: -2147483647, hex: 80000001
//added 2     bin: 1000_0000_0000_0000_0000_0000_0000_0010, dec: -2147483646, hex: 80000002
//added 3     bin: 1000_0000_0000_0000_0000_0000_0000_0011, dec: -2147483645, hex: 80000003
