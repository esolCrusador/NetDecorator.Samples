using NetDecorator;

namespace TracingAndMetricsSample;

public interface IOrderService
{
    string Process(string item);
    Task<string> ProcessAsync(string item);
}

[GenerateDecorator(typeof(TracingAndMetricsDecorator))]
public class OrderService : IOrderService
{
    public string Process(string item) =>
        item == "boom" ? throw new InvalidOperationException("boom") : $"Processed {item}";

    public async Task<string> ProcessAsync(string item)
    {
        await Task.Yield();
        return $"Processed {item}";
    }
}
