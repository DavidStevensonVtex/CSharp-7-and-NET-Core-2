namespace StaticConstructorExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"User-preferences: BackColor is: {UserPreferences.BackColor}");
        }
    }
}

// Output: User-preferences: BackColor is: Green