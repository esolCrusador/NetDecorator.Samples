using System.Diagnostics.Metrics;

namespace MetricsSample;

public static class Program
{
    public static async Task Main()
    {
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == MetricsDecorator.MeterName)
                meterListener.EnableMeasurementEvents(instrument);
        };
        listener.SetMeasurementEventCallback<long>((instrument, measurement, tags, state) =>
            Console.WriteLine(
                $"histogram {instrument.Name} = {measurement} ms (method={GetMethodTag(tags)})"));
        listener.Start();

        IOrderService orders = new OrderServiceDecorated(new OrderService(), new MetricsDecorator());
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
