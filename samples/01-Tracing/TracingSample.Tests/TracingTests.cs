using System.Diagnostics;
using FluentAssertions;
using Xunit;

namespace TracingSample.Tests;

[Trait("Category", "Fast")]
public class TracingTests
{
    private static ActivityListener CreateListener(List<Activity> activities)
    {
        var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == TracingDecorator.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStopped = activity => activities.Add(activity)
        };
        ActivitySource.AddActivityListener(listener);
        return listener;
    }

    private static IOrderService CreateDecorated() =>
        new OrderServiceDecorated(new OrderService(), new TracingDecorator());

    [Fact]
    public void SyncCall_CreatesActivityNamedAfterMethod()
    {
        var activities = new List<Activity>();
        using var listener = CreateListener(activities);

        CreateDecorated().Process("book").Should().Be("Processed book");

        activities.Should().ContainSingle()
            .Which.OperationName.Should().Be("OrderService.Process");
        activities[0].Status.Should().Be(ActivityStatusCode.Unset);
    }

    [Fact]
    public async Task AsyncCall_CreatesActivityNamedAfterMethod()
    {
        var activities = new List<Activity>();
        using var listener = CreateListener(activities);

        (await CreateDecorated().ProcessAsync("pen")).Should().Be("Processed pen");

        activities.Should().ContainSingle()
            .Which.OperationName.Should().Be("OrderService.ProcessAsync");
    }

    [Fact]
    public void Exception_TagsActivityAsError()
    {
        var activities = new List<Activity>();
        using var listener = CreateListener(activities);
        var orders = CreateDecorated();

        var act = () => orders.Process("boom");

        act.Should().Throw<InvalidOperationException>().WithMessage("boom");
        activities.Should().ContainSingle();
        activities[0].Status.Should().Be(ActivityStatusCode.Error);
        activities[0].Events.Any(e => e.Name == "exception").Should().BeTrue();
    }
}
