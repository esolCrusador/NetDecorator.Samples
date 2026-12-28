using System.Diagnostics;

namespace TracingSample;

public static class Program
{
    public static async Task Main()
    {
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == TracingDecorator.SourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStopped = activity => Console.WriteLine($"activity {activity.OperationName} [{activity.Status}]")
        };
        ActivitySource.AddActivityListener(listener);

        IOrderService orders = new OrderServiceDecorated(new OrderService(), new TracingDecorator());
        Console.WriteLine(orders.Process("book"));
        Console.WriteLine(await orders.ProcessAsync("pen"));
    }
}
