using DataLib;

namespace EnumerableSample
{
    class GroupingSamples
    {
        internal static void Execute()
        {
            Grouping();
            GroupingWithMethods();
            GroupingWithVariables();
            GroupingWithAnonymousTypes();
            GroupingAndNestedObjects();
            GroupingAndNestedObjectsWithMethods();
        }

        public static void Grouping()
        {
            Console.WriteLine("GroupingSamples.Grouping");
            var countries = from r in Formula1.GetChampions()
                            group r by r.Country into g
                            orderby g.Count() descending, g.Key
                            where g.Count() >= 2
                            select new
                            {
                                Country = g.Key,
                                Count = g.Count()
                            };

            foreach (var item in countries)
            {
                Console.WriteLine($"{item.Country,-10} {item.Count}");
            }
            Console.WriteLine();
        }
        // Output
        //GroupingSamples.Grouping
        //UK         10
        //Brazil     3
        //Finland    3
        //Germany    3
        //Australia  2
        //Austria    2
        //Italy      2
        //USA        2

        public static void GroupingWithMethods()
        {
            Console.WriteLine("GroupingSamples.GroupingWithMethods");
            var countries = Formula1.GetChampions()
              .GroupBy(r => r.Country)
              .OrderByDescending(g => g.Count())
              .ThenBy(g => g.Key)
              .Where(g => g.Count() >= 2)
              .Select(g => new
              {
                  Country = g.Key,
                  Count = g.Count()
              });


            foreach (var item in countries)
            {
                Console.WriteLine($"{item.Country,-10} {item.Count}");
            }
            Console.WriteLine();
        }
        // Output
        //GroupingSamples.GroupingWithMethods
        //UK         10
        //Brazil     3
        //Finland    3
        //Germany    3
        //Australia  2
        //Austria    2
        //Italy      2
        //USA        2

        public static void GroupingWithVariables()
        {
            Console.WriteLine("GroupingSamples.GroupingWithVariables");
            var countries = from r in Formula1.GetChampions()
                            group r by r.Country into g
                            let count = g.Count()
                            orderby count descending, g.Key
                            where count >= 2
                            select new
                            {
                                Country = g.Key,
                                Count = count
                            };

            foreach (var item in countries)
            {
                Console.WriteLine($"{item.Country,-10} {item.Count}");
            }
            Console.WriteLine();
        }
        // Output
        //GroupingSamples.GroupingWithVariables
        //UK         10
        //Brazil     3
        //Finland    3
        //Germany    3
        //Australia  2
        //Austria    2
        //Italy      2
        //USA        2

        public static void GroupingWithAnonymousTypes()
        {
            Console.WriteLine("GroupingSamples.GroupingWithAnonymousTypes");
            var countries = Formula1.GetChampions()
              .GroupBy(r => r.Country)
              .Select(g => new { Group = g, Count = g.Count() })
              .OrderByDescending(g => g.Count)
              .ThenBy(g => g.Group.Key)
              .Where(g => g.Count >= 2)
              .Select(g => new
              {
                  Country = g.Group.Key,
                  g.Count
              });

            foreach (var item in countries)
            {
                Console.WriteLine($"{item.Country,-10} {item.Count}");
            }
            Console.WriteLine();
        }

        public static void GroupingAndNestedObjects()
        {
            Console.WriteLine("GroupingSamples.GroupingAndNestedObjects");
            var countries = from r in Formula1.GetChampions()
                            group r by r.Country into g
                            let count = g.Count()
                            orderby count descending, g.Key
                            where count >= 2
                            select new
                            {
                                Country = g.Key,
                                Count = count,
                                Racers = from r1 in g
                                         orderby r1.LastName
                                         select r1.FirstName + " " + r1.LastName
                            };
            foreach (var item in countries)
            {
                Console.WriteLine($"{item.Country,-10} {item.Count}");
                foreach (var name in item.Racers)
                {
                    Console.Write($"{name}; ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        // Output
        //GroupingSamples.GroupingAndNestedObjects
        //UK         10
        //Jenson Button; Jim Clark; Lewis Hamilton; Mike Hawthorn; Graham Hill; Damon Hill; James Hunt; Nigel Mansell; Jackie Stewart; John Surtees;
        //        Brazil     3
        //Emerson Fittipaldi; Nelson Piquet; Ayrton Senna;
        //        Finland    3
        //Mika Hakkinen; Kimi Räikkönen; Keke Rosberg;
        //        Germany    3
        //Nico Rosberg; Michael Schumacher; Sebastian Vettel;
        //        Australia  2
        //Jack Brabham; Alan Jones;
        //        Austria    2
        //Niki Lauda; Jochen Rindt;
        //        Italy      2
        //Alberto Ascari; Nino Farina;
        //        USA        2
        //Mario Andretti; Phil Hill;

        public static void GroupingAndNestedObjectsWithMethods()
        {
            Console.WriteLine("GroupingSamples.GroupingAndNestedObjectsWithMethods");
            var countries = Formula1.GetChampions()
                .GroupBy(r => r.Country)
                .Select(g => new
                {
                    Group = g,
                    g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(g => g.Count)
                .ThenBy(g => g.Key)
                .Where(g => g.Count >= 2)
                .Select(g => new
                {
                    Country = g.Key,
                    g.Count,
                    Racers = g.Group.OrderBy(r => r.LastName).Select(r => r.FirstName + " " + r.LastName)
                });

            foreach (var item in countries)
            {
                Console.WriteLine($"{item.Country,-10} {item.Count}");
                foreach (var name in item.Racers)
                {
                    Console.Write($"{name}; ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        // Output
        //GroupingSamples.GroupingAndNestedObjectsWithMethods
        //UK         10
        //Jenson Button; Jim Clark; Lewis Hamilton; Mike Hawthorn; Graham Hill; Damon Hill; James Hunt; Nigel Mansell; Jackie Stewart; John Surtees;
        //        Brazil     3
        //Emerson Fittipaldi; Nelson Piquet; Ayrton Senna;
        //        Finland    3
        //Mika Hakkinen; Kimi Räikkönen; Keke Rosberg;
        //        Germany    3
        //Nico Rosberg; Michael Schumacher; Sebastian Vettel;
        //        Australia  2
        //Jack Brabham; Alan Jones;
        //        Austria    2
        //Niki Lauda; Jochen Rindt;
        //        Italy      2
        //Alberto Ascari; Nino Farina;
        //        USA        2
        //Mario Andretti; Phil Hill;
    }
}
