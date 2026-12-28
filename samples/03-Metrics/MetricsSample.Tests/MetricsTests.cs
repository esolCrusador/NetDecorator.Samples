using System.Diagnostics.Metrics;
using FluentAssertions;
using Xunit;

namespace MetricsSample.Tests;

[Trait("Category", "Fast")]
public class MetricsTests
{
    private static (List<(long Value, string? Method)> Measurements, MeterListener Listener) CreateListener()
    {
        var measurements = new List<(long Value, string? Method)>();
        var listener = new MeterListener
        {
            InstrumentPublished = (instrument, meterListener) =>
            {
                if (instrument.Meter.Name == MetricsDecorator.MeterName)
                    meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((instrument, measurement, tags, state) =>
            measurements.Add((measurement, MethodTag(tags))));
        listener.Start();
        return (measurements, listener);
    }

    private static IOrderService CreateDecorated() =>
        new OrderServiceDecorated(new OrderService(), new MetricsDecorator());

    private static string? MethodTag(ReadOnlySpan<KeyValuePair<string, object?>> tags)
    {
        foreach (var tag in tags)
        {
            if (tag.Key == "method")
                return tag.Value as string;
        }

        return null;
    }

    [Fact]
    public void SyncCall_RecordsDurationMeasurement()
    {
        var (measurements, listener) = CreateListener();
        using var _ = listener;

        CreateDecorated().Process("book").Should().Be("Processed book");

        measurements.Should().ContainSingle()
            .Which.Method.Should().Be("OrderService.Process");
        measurements[0].Value.Should().BeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public async Task AsyncCall_RecordsDurationMeasurement()
    {
        var (measurements, listener) = CreateListener();
        using var _ = listener;

        (await CreateDecorated().ProcessAsync("pen")).Should().Be("Processed pen");

        measurements.Should().ContainSingle()
            .Which.Method.Should().Be("OrderService.ProcessAsync");
    }

    [Fact]
    public void Exception_StillRecordsDuration()
    {
        var (measurements, listener) = CreateListener();
        using var _ = listener;
        var orders = CreateDecorated();

        var act = () => orders.Process("boom");

        act.Should().Throw<InvalidOperationException>().WithMessage("boom");
        measurements.Should().ContainSingle()
            .Which.Method.Should().Be("OrderService.Process");
    }
}
