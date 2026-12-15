namespace Wrox.ProCSharp.Collections
{
    class Program
    {
        static void Main()
        {
            var books = new SortedList<string, string>();
            books.Add("Professional WPF Programming", "978–0–470–04180–2");
            books.Add("Professional ASP.NET MVC 5", "978–1–118-79475–3");

            books["Beginning C# 6 Programming"] = "978-1-119-09668-9";
            books["Professional C# 6 and .NET Core 1.0"] = "978-1-119-09660-3";

            foreach (KeyValuePair<string, string> book in books)
            {
                Console.WriteLine($"{book.Key}, {book.Value}");
            }
            Console.WriteLine();

            foreach (string isbn in books.Values)
            {
                Console.WriteLine(isbn);
            }
            Console.WriteLine();

            foreach (string title in books.Keys)
            {
                Console.WriteLine(title);
            }
            Console.WriteLine();

            {
                string title = "Professional C# 8";
                if (!books.TryGetValue(title, out string isbn))
                {
                    Console.WriteLine($"{title} not found");
                }
            }
        }
    }
}

// Output
//Beginning C# 6 Programming, 978-1-119-09668-9
//Professional ASP.NET MVC 5, 978-1-118-79475-3
//Professional C# 6 and .NET Core 1.0, 978-1-119-09660-3
//Professional WPF Programming, 978-0-470-04180-2

//978-1-119-09668-9
//978-1-118-79475-3
//978-1-119-09660-3
//978-0-470-04180-2

//Beginning C# 6 Programming
//Professional ASP.NET MVC 5
//Professional C# 6 and .NET Core 1.0
//Professional WPF Programming

//Professional C# 8 not found