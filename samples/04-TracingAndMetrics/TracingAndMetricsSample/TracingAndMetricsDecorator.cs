using System.Diagnostics;
using System.Diagnostics.Metrics;
using NetDecorator;

namespace TracingAndMetricsSample;

/// <summary>
/// Combined tracing + metrics decorator: the <see cref="Activity"/> is the
/// session state. On stop, the duration is taken from
/// <see cref="Activity.StartTimeUtc"/> (no timer objects), tagged onto the
/// activity as <c>duration.ms</c>, and recorded to the histogram.
/// </summary>
public class TracingAndMetricsDecorator : IDecorator
{
    public const string SourceName = "NetDecorator.Samples.TracingAndMetrics";
    public const string MeterName = "NetDecorator.Samples.TracingAndMetrics";
    public const string HistogramName = "decorator.duration";

    private static readonly ActivitySource Source = new(SourceName);
    private static readonly Meter Meter = new(MeterName);

    private static readonly Histogram<long> Duration = Meter.CreateHistogram<long>(
        HistogramName, unit: "ms", description: "Decorated call duration");

    public ExecutionHandler ExecutionHandler { get; } = new ExecutionHandler<Activity?>
    {
        OnStart = (className, methodName) => Source.StartActivity($"{className}.{methodName}"),
        OnException = (activity, _, _, exception, arguments) =>
        {
            activity?.SetStatus(ActivityStatusCode.Error, exception.Message);
            activity?.AddException(exception);
        },
        OnStop = (activity, className, methodName) =>
        {
            if (activity is null)
                return;

            var elapsedMs = (long)Math.Round((DateTimeOffset.UtcNow - activity.StartTimeUtc).TotalMilliseconds);
            activity.SetTag("duration.ms", elapsedMs);
            Duration.Record(elapsedMs, new KeyValuePair<string, object?>("method", $"{className}.{methodName}"));
            activity.Dispose();
        }
    };
}
