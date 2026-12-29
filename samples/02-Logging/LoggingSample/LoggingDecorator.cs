using NetDecorator;

namespace LoggingSample;

/// <summary>
/// Logging-only decorator: argument, result, and exception lines are all
/// prefixed with the method name supplied in every hook invocation.
/// </summary>
public class LoggingDecorator : IDecorator
{
    public LoggingDecorator(TextWriter writer)
    {
        ExecutionHandler = new()
        {
            OnStart = (_, _) => null,
            OnLogArguments = (_, _, methodName, arguments) =>
                writer.WriteLine($"[{methodName}] args: {string.Join(", ", arguments.Select(a => $"{a.Name}={a.Value}"))}"),
            OnResult = (_, _, methodName, result) => writer.WriteLine($"[{methodName}] result: {result}"),
            OnException = (_, _, methodName, exception, _) =>
                writer.WriteLine($"[{methodName}] error: {exception.GetType().Name}: {exception.Message}"),
            OnStop = (_, _, _) => { }
        };
    }

    public ExecutionHandler ExecutionHandler { get; }
}
