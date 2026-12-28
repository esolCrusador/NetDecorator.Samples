using FluentAssertions;
using Xunit;

namespace LoggingSample.Tests;

[Trait("Category", "Fast")]
public class LoggingTests
{
    private static (IGreeter Greeter, StringWriter Writer) Create()
    {
        var writer = new StringWriter();
        IGreeter greeter = new GreeterDecorated(new Greeter(), new LoggingDecorator(writer));
        return (greeter, writer);
    }

    [Fact]
    public void SuccessfulCalls_LogArgumentsAndResults()
    {
        var (greeter, writer) = Create();

        greeter.Greet("World").Should().Be("Hello World");
        greeter.Add(2, 3).Should().Be(5);

        var output = writer.ToString();
        output.Should().Contain("[Greet] args: name=World");
        output.Should().Contain("[Greet] result: Hello World");
        output.Should().Contain("[Add] args: a=2, b=3");
        output.Should().Contain("[Add] result: 5");
    }

    [Fact]
    public void FailingCall_LogsExceptionAndRethrows()
    {
        var (greeter, writer) = Create();

        var act = () => greeter.Greet("boom");

        act.Should().Throw<InvalidOperationException>().WithMessage("boom");
        var output = writer.ToString();
        output.Should().Contain("[Greet] args: name=boom");
        output.Should().Contain("[Greet] error: InvalidOperationException: boom");
    }
}
