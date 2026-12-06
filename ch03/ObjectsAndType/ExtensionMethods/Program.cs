using ExtensionMethods.Foo;
// using ExtensionMethods.Bar; // importing both namespaces creates an ambiguous compiler error
// The call is ambiguous between the following methods or properties: 'ExtensionMethods.Foo.StringExtensions.GetWordCount(string)' and 'ExtensionMethods.Bar.StringExtensions2.GetWordCount(string)'

namespace ExtensionMethods
{
    namespace Foo
    {
        public static class StringExtensions
        {
            public static int GetWordCount(this string s) =>
                s.Split().Length;
        }
    }

    namespace Bar
    {
        public static class StringExtensions2
        {
            public static int GetWordCount(this string s) =>
                s.Split().Length;
        }
    }

    class Program
    {
        static void Main()
        {
            string fox = "the quick brown fox jumped over the lazy dogs down 9876543210 times";
            int wordCount = fox.GetWordCount();
            Console.WriteLine($"{wordCount} words");
            Console.ReadLine();
        }
    }
}
