using DataLib;

namespace EnumerableSample
{
    public class FilteringSamples
    {
        internal static void Execute()
        {
            Filtering();
            FilteringWithIndex();
            FilteringWithMethods();
            TypeFiltering();
        }
       

        public static void Filtering()
        {
            Console.WriteLine("FilteringSamples.Filtering");
            var racers = from r in Formula1.GetChampions()
                         where r.Wins > 15 && (r.Country == "Brazil" || r.Country == "Austria")
                         select r;

            foreach (var r in racers)
            {
                Console.WriteLine($"{r:A}");
            }
            Console.WriteLine();
        }
        // Output
        //FilteringSamples.Filtering
        //Niki Lauda, country: Austria; starts: 173, wins: 25
        //Nelson Piquet, country: Brazil; starts: 204, wins: 23
        //Ayrton Senna, country: Brazil; starts: 161, wins: 41

        public static void FilteringWithIndex()
        {
            Console.WriteLine("FilteringSamples.FilteringWithIndex");
            var racers = Formula1.GetChampions()
                .Where((r, index) => r.LastName.StartsWith("A") && index % 2 != 0);
            foreach (var r in racers)
            {
                Console.WriteLine($"{r:A}");
            }
            Console.WriteLine();
        }
        // Output
        //FilteringSamples.FilteringWithIndex
        //Alberto Ascari, country: Italy; starts: 32, wins: 13
        //Fernando Alonso, country: Spain; starts: 314, wins: 32

        public static void FilteringWithMethods()
        {
            Console.WriteLine("FilteringSamples.FilteringWithMethods");
            var racers = Formula1.GetChampions()
                .Where(r => r.Wins > 15 && (r.Country == "Brazil" || r.Country == "Austria"));

            foreach (var r in racers)
            {
                Console.WriteLine($"{r:A}");
            }
            Console.WriteLine();
        }
        // Output
        // FilteringSamples.FilteringWithMethods
        //Niki Lauda, country: Austria; starts: 173, wins: 25
        //Nelson Piquet, country: Brazil; starts: 204, wins: 23
        //Ayrton Senna, country: Brazil; starts: 161, wins: 41

        public static void TypeFiltering()
        {
            Console.WriteLine("FilteringSamples.TypeFiltering");
            object[] data = { "one", 2, 3, "four", "five", 6 };
            var query = data.OfType<string>();
            foreach (var s in query)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine();
        }
        // Output
        // FilteringSamples.TypeFiltering
        //one
        //four
        //five
    }
}
