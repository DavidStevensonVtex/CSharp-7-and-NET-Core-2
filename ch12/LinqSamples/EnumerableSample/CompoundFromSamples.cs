using DataLib;
using System.Text;

namespace EnumerableSample
{
    class CompoundFromSamples
    {
        internal static void Execute()
        {
            CompoundFrom();
            CompoundFromWithMethods();
        }

        public static void CompoundFrom()
        {
            Console.WriteLine("CompoundFromSamples.CompoundFrom");
            var ferrariDrivers = from r in Formula1.GetChampions()
                                 from c in r.Cars
                                 where c == "Ferrari"
                                 orderby r.LastName
                                 select $"{r.FirstName} {r.LastName}";

            foreach (var racer in ferrariDrivers)
            {
                Console.WriteLine(racer);
            }
            Console.WriteLine();
        }
        // Output
        //CompoundFromSamples.CompoundFrom
        //Alberto Ascari
        //Juan Manuel Fangio
        //Mike Hawthorn
        //Phil Hill
        //Niki Lauda
        //Kimi Räikkönen
        //Jody Scheckter
        //Michael Schumacher
        //John Surtees

        public static void CompoundFromWithMethods()
        {
            Console.WriteLine("CompoundFromSamples.CompoundFromWithMethods");
            var ferrariDrivers = Formula1.GetChampions()
                .SelectMany(r => r.Cars, (r1, cars) => new { Racer1 = r1, Cars1 = cars })
                .Where(item => item.Cars1.Contains("Ferrari"))
                .OrderBy(item => item.Racer1.LastName)
                .Select(item => $"{item.Racer1.FirstName} {item.Racer1.LastName}");

            foreach (var racer in ferrariDrivers)
            {
                Console.WriteLine(racer);
            }
            Console.WriteLine();
        }
        // Output
        // CompoundFromSamples.CompoundFromWithMethods
        //Alberto Ascari
        //Juan Manuel Fangio
        //Mike Hawthorn
        //Phil Hill
        //Niki Lauda
        //Kimi Räikkönen
        //Jody Scheckter
        //Michael Schumacher
        //John Surtees
    }
}
