namespace LoggingSample;

public static class Program
{
    public static void Main()
    {
        IGreeter greeter = new GreeterDecorated(new Greeter(), new LoggingDecorator(Console.Out));

        Console.WriteLine(greeter.Greet("World"));
        Console.WriteLine(greeter.Add(2, 3));

        try
        {
            greeter.Greet("boom");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"caught: {ex.Message}");
        }
    }
}
