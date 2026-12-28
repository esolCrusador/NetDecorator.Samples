using NetDecorator;

namespace LoggingSample;

/// <summary>
/// Logging-only decorator: argument, result, and exception lines are all
/// prefixed with the method name supplied in every hook invocation.
/// </summary>
public class LoggingDecorator : IDecorator
{
    private readonly TextWriter _writer;

    public LoggingDecorator(TextWriter writer) => _writer = writer;

    public ExecutionHandler OnExecution() => new()
    {
        OnStart = (_, _) => null,
        OnLogArguments = (_, _, methodName, arguments) =>
            _writer.WriteLine($"[{methodName}] args: {string.Join(", ", arguments.Select(a => $"{a.Name}={a.Value}"))}"),
        OnResult = (_, _, methodName, result) => _writer.WriteLine($"[{methodName}] result: {result}"),
        OnException = (_, _, methodName, exception, _) =>
            _writer.WriteLine($"[{methodName}] error: {exception.GetType().Name}: {exception.Message}"),
        OnStop = (_, _, _) => { }
    };
}
