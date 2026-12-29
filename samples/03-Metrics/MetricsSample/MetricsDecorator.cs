using System.Diagnostics.Metrics;
using NetDecorator;

namespace MetricsSample;

/// <summary>
/// Metrics-only decorator: the session state is just the start timestamp;
/// <c>OnStop</c> records the elapsed milliseconds to the histogram tagged
/// with the method name. No <see cref="System.Diagnostics.Activity"/>, no timer objects.
/// </summary>
public class MetricsDecorator : IDecorator
{
    public const string MeterName = "NetDecorator.Samples.Metrics";
    public const string HistogramName = "decorator.duration";

    private static readonly Meter Meter = new(MeterName);

    private static readonly Histogram<long> Duration = Meter.CreateHistogram<long>(
        HistogramName, unit: "ms", description: "Decorated call duration");

    public ExecutionHandler ExecutionHandler { get; } = new ExecutionHandler<long>
    {
        OnStart = (_, _) => DateTimeOffset.UtcNow.UtcTicks,
        OnStop = (startTicks, className, methodName) =>
        {
            var elapsedMs = (DateTimeOffset.UtcNow.UtcTicks - startTicks) / TimeSpan.TicksPerMillisecond;
            Duration.Record(elapsedMs, new KeyValuePair<string, object?>("method", $"{className}.{methodName}"));
        }
    };
}
