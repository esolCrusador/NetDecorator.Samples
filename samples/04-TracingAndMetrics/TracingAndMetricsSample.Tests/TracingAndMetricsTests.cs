using System.Diagnostics;
using System.Diagnostics.Metrics;
using FluentAssertions;
using Xunit;

namespace TracingAndMetricsSample.Tests;

[Trait("Category", "Fast")]
public class TracingAndMetricsTests
{
    private static ActivityListener CreateActivityListener(List<Activity> activities)
    {
        var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == TracingAndMetricsDecorator.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStopped = activity => activities.Add(activity)
        };
        ActivitySource.AddActivityListener(listener);
        return listener;
    }

    private static MeterListener CreateMeterListener(List<(long Value, string? Method)> measurements)
    {
        var listener = new MeterListener
        {
            InstrumentPublished = (instrument, meterListener) =>
            {
                if (instrument.Meter.Name == TracingAndMetricsDecorator.MeterName)
                    meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((instrument, measurement, tags, state) =>
            measurements.Add((measurement, MethodTag(tags))));
        listener.Start();
        return listener;
    }

    private static IOrderService CreateDecorated() =>
        new OrderServiceDecorated(new OrderService(), new TracingAndMetricsDecorator());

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
    public void SyncCall_TagsActivityWithDurationAndRecordsHistogram()
    {
        var activities = new List<Activity>();
        var measurements = new List<(long Value, string? Method)>();
        using var activityListener = CreateActivityListener(activities);
        using var meterListener = CreateMeterListener(measurements);

        CreateDecorated().Process("book").Should().Be("Processed book");

        activities.Should().ContainSingle();
        var activity = activities[0];
        activity.OperationName.Should().Be("OrderService.Process");
        activity.Status.Should().Be(ActivityStatusCode.Unset);
        var durationMs = activity.GetTagItem("duration.ms");
        durationMs.Should().NotBeNull();
        ((long)durationMs!).Should().BeGreaterThanOrEqualTo(0);

        measurements.Should().ContainSingle()
            .Which.Method.Should().Be("OrderService.Process");
        measurements[0].Value.Should().Be((long)durationMs!);
    }

    [Fact]
    public void Exception_TagsActivityAsErrorAndStillRecordsDuration()
    {
        var activities = new List<Activity>();
        var measurements = new List<(long Value, string? Method)>();
        using var activityListener = CreateActivityListener(activities);
        using var meterListener = CreateMeterListener(measurements);
        var orders = CreateDecorated();

        var act = () => orders.Process("boom");

        act.Should().Throw<InvalidOperationException>().WithMessage("boom");
        activities.Should().ContainSingle();
        activities[0].Status.Should().Be(ActivityStatusCode.Error);
        activities[0].GetTagItem("duration.ms").Should().NotBeNull();
        measurements.Should().ContainSingle()
            .Which.Method.Should().Be("OrderService.Process");
    }
}
