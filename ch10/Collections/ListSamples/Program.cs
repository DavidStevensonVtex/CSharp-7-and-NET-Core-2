using System.Security.Claims;

namespace ListSamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var graham = new Racer(7, "Graham", "Hill", "UK", 14);
            var emerson = new Racer(13, "Emerson", "Fittipaldi", "Brazil", 14);
            var mario = new Racer(16, "Mario", "Andretti", "USA", 12);

            var racers = new List<Racer>(20) { graham, emerson, mario };

            racers.Add(new Racer(24, "Michael", "Schumacher", "Germany", 91));
            racers.Add(new Racer(27, "Mika", "Hakkinen", "Finland", 20));

            racers.AddRange(new Racer[] {
               new Racer(14, "Niki", "Lauda", "Austria", 25),
               new Racer(21, "Alain", "Prost", "France", 51)});

            // insert elements

            racers.Insert(3, new Racer(6, "Phil", "Hill", "USA", 3));

            // accessing elements

            for (int i = 0; i < racers.Count; i++)
            {
                Console.WriteLine(racers[i]);
            }
            Console.WriteLine();

            foreach (var r in racers)
            {
                Console.WriteLine(r);
            }
            Console.WriteLine();

            // Output
            //Graham Hill
            //Emerson Fittipaldi
            //Mario Andretti
            //Phil Hill
            //Michael Schumacher
            //Mika Hakkinen
            //Niki Lauda
            //Alain Prost

            //Graham Hill
            //Emerson Fittipaldi
            //Mario Andretti
            //Phil Hill
            //Michael Schumacher
            //Mika Hakkinen
            //Niki Lauda
            //Alain Prost

        }
    }
}
