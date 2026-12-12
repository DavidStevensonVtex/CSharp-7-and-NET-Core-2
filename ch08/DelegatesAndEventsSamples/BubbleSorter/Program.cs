namespace Wrox.ProCSharp.Delegates
{
    class Program
    {
        static void Main()
        {
            Employee[] employees =
            {
                new Employee("Bugs Bunny", 20000),
                new Employee("Elmer Fudd", 10000),
                new Employee("Daffy Duck", 25000),
                new Employee("Wile Coyote", 1000000.38m),
                new Employee("Foghorn Leghorn", 23000),
                new Employee("RoadRunner", 50000)
            };

            BubbleSorter.Sort(employees, Employee.CompareSalary);

            foreach (var employee in employees)
            {
                Console.WriteLine(employee);
            }
        }
    }
}

// Output
//Elmer Fudd, $10,000.00
//Bugs Bunny, $20,000.00
//Foghorn Leghorn, $23,000.00
//Daffy Duck, $25,000.00
//RoadRunner, $50,000.00
//Wile Coyote, $1,000,000.38