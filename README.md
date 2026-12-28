# NetDecorator Samples

Runnable samples for [**NetDecorator**](https://github.com/esolCrusador/NetDecorator) —
source-generated decorators driven by execution hooks. Each sample is a small
console app with Fast xUnit tests and consumes the published `NetDecorator`
NuGet package (version pinned in `samples/Directory.Build.props`), so a plain
clone builds with no extra setup.

| Sample | Shows |
|---|---|
| [01-Tracing](samples/01-Tracing) | `ActivitySource` activity per call; exceptions tag the activity as error |
| [02-Logging](samples/02-Logging) | `OnLogArguments` + result/exception logging to a `TextWriter` |
| [03-Metrics](samples/03-Metrics) | `Meter` histogram recorded per call (duration only, no tracing) |
| [04-TracingAndMetrics](samples/04-TracingAndMetrics) | One decorator combining both; duration taken from `Activity.StartTimeUtc` |

Build and test everything:

```powershell
dotnet build samples.slnx
dotnet test samples.slnx
```
