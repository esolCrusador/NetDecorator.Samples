# Agent guidance

Samples for [NetDecorator](https://github.com/esolCrusador/NetDecorator).
When adding or modifying samples, follow the library's usage guidance:

- Decorate service/I/O boundary types only (one decorated service per
  sample, e.g. `IOrderService`, `IGreeter`) — never per-item helpers in
  tight loops. Measured on .NET 10 (see NetDecorator README → Benchmarks):
  the no-op wrapper costs ~5–6 ns and 0 B, but an enabled `Activity` span
  costs ~220 ns and ~550 B per call (listener-free: ~66 ns / 136 B).
- Initialize the handler once via the get-only property
  (`public ExecutionHandler ExecutionHandler { get; }`, auto-property initializer
  or constructor assignment) — never allocate a fresh handler per call.
- Conversion from `ExecutionHandler<TSession>` to `ExecutionHandler` is
  implicit — no need to call `.ToNoneGeneric()` explicitly.
- Leave optional hooks (`OnResult`, `OnException`, `OnLogArguments`) null
  unless the sample demonstrates them; unset hooks cost nothing.
- If a sample grows a DI registration example, prefer `AddSingleton` for
  stateless services and decorators (avoids per-request wrapper
  allocations); use `AddScoped`/`AddTransient` only when dependencies
  require it, and never capture a scoped dependency inside a singleton
  wrapper.
