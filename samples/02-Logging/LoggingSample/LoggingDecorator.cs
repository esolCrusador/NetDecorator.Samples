using NetDecorator;

namespace LoggingSample;

/// <summary>
/// Logging-only decorator: the method name is the session state, so argument,
/// result, and exception lines all carry it.
/// </summary>
public class LoggingDecorator : IDecorator
{
    private readonly TextWriter _writer;

    public LoggingDecorator(TextWriter writer) => _writer = writer;

    public ExecutionHandler OnExecution() => new ExecutionHandler<string>
    {
        OnStart = (className, methodName) => methodName,
        OnLogArguments = (method, arguments) =>
            _writer.WriteLine($"[{method}] args: {string.Join(", ", arguments.Select(a => $"{a.Name}={a.Value}"))}"),
        OnResult = (method, result) => _writer.WriteLine($"[{method}] result: {result}"),
        OnException = (method, exception, arguments) =>
            _writer.WriteLine($"[{method}] error: {exception.GetType().Name}: {exception.Message}"),
        OnStop = _ => { }
    }.ToNoneGeneric();
}
