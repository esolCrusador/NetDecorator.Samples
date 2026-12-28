using NetDecorator;

namespace LoggingSample;

public interface IGreeter
{
    string Greet(string name);
    int Add(int a, int b);
}

[GenerateDecorator(typeof(LoggingDecorator))]
public class Greeter : IGreeter
{
    public string Greet(string name) =>
        name == "boom" ? throw new InvalidOperationException("boom") : $"Hello {name}";

    public int Add(int a, int b) => a + b;
}
