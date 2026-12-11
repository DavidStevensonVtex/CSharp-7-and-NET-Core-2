using Wrox.ProCSharp.Arrays;

namespace SimpleArrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] myArray1 = new int[4];
            int[] myArray2 = new int[4] { 4, 7, 11, 2 };
            int[] myArray3 = { 4, 7, 11, 2 };

            SimpleArrays();
            TwoDim();
            ThreeDim();
        }

        static void ThreeDim()
        {
            int[,,] threedim = {
                    { { 1, 2 }, { 3, 4 } },
                    { { 5, 6 }, { 7, 8 } },
                    { { 9, 10 }, { 11, 12 } }
                   };

            Console.WriteLine(threedim[0, 1, 1]);
        }

        static void TwoDim()
        {
            int[,] twodim = new int[3, 3];
            twodim[0, 0] = 1;
            twodim[0, 1] = 2;
            twodim[0, 2] = 3;
            twodim[1, 0] = 4;
            twodim[1, 1] = 5;
            twodim[1, 2] = 6;
            twodim[2, 0] = 7;
            twodim[2, 1] = 8;
            twodim[2, 2] = 9;
        }
        static void SimpleArrays()
        {
            var myPersons = new Person[2];

            myPersons[0] = new Person("Ayrton", "Senna");
            myPersons[1] = new Person("Michael", "Schumacher");

            Person[] myPersons2 =
            {
                new Person("Ayrton", "Senna"),
                new Person("Michael", "Schumacher")
            };
        }
    }
}
