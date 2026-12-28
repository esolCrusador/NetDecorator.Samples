using System.Diagnostics;
using NetDecorator;

namespace TracingSample;

/// <summary>
/// Tracing-only decorator: the <see cref="Activity"/> itself is the session state.
/// </summary>
public class TracingDecorator : IDecorator
{
    public const string SourceName = "NetDecorator.Samples.Tracing";

    private static readonly ActivitySource Source = new(SourceName);

    public ExecutionHandler OnExecution() => new ExecutionHandler<Activity?>
    {
        OnStart = (className, methodName) => Source.StartActivity($"{className}.{methodName}"),
        OnException = (activity, exception, arguments) =>
        {
            activity?.SetStatus(ActivityStatusCode.Error, exception.Message);
            activity?.AddException(exception);
        },
        OnStop = activity => activity?.Dispose()
    }.ToNoneGeneric();
}
