using DataLib;

namespace EnumerableSample
{
    class SortingSamples
    {
        internal static void Execute()
        {
            SortDescending();
            SortDescendingWithMethods();
            SortMultiple();
            SortMultipleWithMethods();
        }

        public static void SortMultiple()
        {
            Console.WriteLine("SortingSamples.SortMultiple");
            Console.WriteLine("Show the first 10 champions ordered by country, lastname, firstname");
            Console.WriteLine();

            var racers = (from r in Formula1.GetChampions()
                          orderby r.Country, r.LastName, r.FirstName
                          select r).Take(10);

            foreach (var racer in racers)
            {
                Console.WriteLine($"{racer.Country}: {racer.LastName}, {racer.FirstName}");
            }
            Console.WriteLine();
        }
        // Output
        //SortingSamples.SortMultiple
        //Show the first 10 champions ordered by country, lastname, firstname

        //Argentina: Fangio, Juan Manuel
        //Australia: Brabham, Jack
        //Australia: Jones, Alan
        //Austria: Lauda, Niki
        //Austria: Rindt, Jochen
        //Brazil: Fittipaldi, Emerson
        //Brazil: Piquet, Nelson
        //Brazil: Senna, Ayrton
        //Canada: Villeneuve, Jacques
        //Finland: Hakkinen, Mika

        public static void SortMultipleWithMethods()
        {
            Console.WriteLine("SortingSamples.SortMultipleWithMethods");
            var racers = Formula1.GetChampions()
                            .OrderBy(r => r.Country)
                            .ThenBy(r => r.LastName)
                            .ThenBy(r => r.FirstName)
                            .Take(10);

            foreach (var racer in racers)
            {
                Console.WriteLine($"{racer.Country}: {racer.LastName}, {racer.FirstName}");
            }
            Console.WriteLine();
        }
        // Output
        //SortingSamples.SortMultipleWithMethods
        //Argentina: Fangio, Juan Manuel
        //Australia: Brabham, Jack
        //Australia: Jones, Alan
        //Austria: Lauda, Niki
        //Austria: Rindt, Jochen
        //Brazil: Fittipaldi, Emerson
        //Brazil: Piquet, Nelson
        //Brazil: Senna, Ayrton
        //Canada: Villeneuve, Jacques
        //Finland: Hakkinen, Mika

        public static void SortDescending()
        {
            Console.WriteLine("SortingSamples.SortDescending");
            Console.WriteLine("Show all champions from Brazil ordered by wins descending");
            Console.WriteLine();

            var racers = from r in Formula1.GetChampions()
                         where r.Country == "Brazil"
                         orderby r.Wins descending
                         select r;

            foreach (var r in racers)
            {
                Console.WriteLine($"{r:A}");
            }
            Console.WriteLine();
        }
        // Output
        //SortingSamples.SortDescending
        //Show all champions from Brazil ordered by wins descending

        //Ayrton Senna, country: Brazil; starts: 161, wins: 41
        //Nelson Piquet, country: Brazil; starts: 204, wins: 23
        //Emerson Fittipaldi, country: Brazil; starts: 143, wins: 14

        public static void SortDescendingWithMethods()
        {
            Console.WriteLine("SortingSamples.SortDescendingWithMethods");
            Console.WriteLine("Show all champions from Brazil ordered by wins descending");
            Console.WriteLine();
            var racers = Formula1.GetChampions()
                .Where(r => r.Country == "Brazil")
                .OrderByDescending(r => r.Wins);

            foreach (var r in racers)
            {
                Console.WriteLine($"{r:A}");
            }
            Console.WriteLine();
        }
        // Output
        //SortingSamples.SortDescendingWithMethods
        //Show all champions from Brazil ordered by wins descending

        //Ayrton Senna, country: Brazil; starts: 161, wins: 41
        //Nelson Piquet, country: Brazil; starts: 204, wins: 23
        //Emerson Fittipaldi, country: Brazil; starts: 143, wins: 14
    }
}
