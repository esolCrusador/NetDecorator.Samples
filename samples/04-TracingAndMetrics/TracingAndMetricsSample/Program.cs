using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace TracingAndMetricsSample;

public static class Program
{
    public static async Task Main()
    {
        using var activityListener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == TracingAndMetricsDecorator.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStopped = activity => Console.WriteLine(
                $"activity {activity.OperationName} [{activity.Status}] duration.ms={activity.GetTagItem("duration.ms")}")
        };
        ActivitySource.AddActivityListener(activityListener);

        using var meterListener = new MeterListener();
        meterListener.InstrumentPublished = (instrument, listener) =>
        {
            if (instrument.Meter.Name == TracingAndMetricsDecorator.MeterName)
                listener.EnableMeasurementEvents(instrument);
        };
        meterListener.SetMeasurementEventCallback<long>((instrument, measurement, tags, state) =>
            Console.WriteLine(
                $"histogram {instrument.Name} = {measurement} ms (method={GetMethodTag(tags)})"));
        meterListener.Start();

        IOrderService orders = new OrderServiceDecorated(new OrderService(), new TracingAndMetricsDecorator());
        Console.WriteLine(orders.Process("book"));
        Console.WriteLine(await orders.ProcessAsync("pen"));
    }

    private static string? GetMethodTag(ReadOnlySpan<KeyValuePair<string, object?>> tags)
    {
        foreach (var tag in tags)
        {
            if (tag.Key == "method")
                return tag.Value as string;
        }

        return null;
    }
}
