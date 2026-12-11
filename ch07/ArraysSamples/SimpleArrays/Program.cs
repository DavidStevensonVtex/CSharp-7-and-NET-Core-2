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
