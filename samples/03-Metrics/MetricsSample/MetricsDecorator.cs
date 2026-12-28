using System.Diagnostics.Metrics;
using NetDecorator;

namespace MetricsSample;

/// <summary>
/// Metrics-only decorator: the session state is the start timestamp plus the
/// method name; <c>OnStop</c> records the elapsed milliseconds to the histogram.
/// No <see cref="System.Diagnostics.Activity"/>, no timer objects.
/// </summary>
public class MetricsDecorator : IDecorator
{
    public const string MeterName = "NetDecorator.Samples.Metrics";
    public const string HistogramName = "decorator.duration";

    private static readonly Meter Meter = new(MeterName);

    private static readonly Histogram<long> Duration = Meter.CreateHistogram<long>(
        HistogramName, unit: "ms", description: "Decorated call duration");

    public ExecutionHandler OnExecution() => new ExecutionHandler<(long StartTicks, string Method)>
    {
        OnStart = (className, methodName) => (DateTimeOffset.UtcNow.UtcTicks, $"{className}.{methodName}"),
        OnStop = state =>
        {
            var elapsedMs = (DateTimeOffset.UtcNow.UtcTicks - state.StartTicks) / TimeSpan.TicksPerMillisecond;
            Duration.Record(elapsedMs, new KeyValuePair<string, object?>("method", state.Method));
        }
    }.ToNoneGeneric();
}
