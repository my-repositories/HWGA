## RequestMultiplexing (Hard)

**Task:** Implement multiplexed asynchronous requests over a single network connection (`INetworkAdapter`) with zero external dependencies.

### Problem Statement

A single network channel to a server (`INetworkAdapter`) allows sending requests (`WriteAsync`) and reading responses (`ReadAsync`). You must implement `IRequestProcessor` that executes many concurrent requests without blocking each other.

### Constraints and Requirements

- **One channel for all requests.** No additional connections may be opened.
- **Arbitrary response order.** The server responds with varying delays — `ReadAsync` returns the next arriving response, not the response to the last sent request. You must match `Response.Id` to `Request.Id` yourself.
- **No thread safety in the adapter.** Calls to `WriteAsync` from multiple threads must be synchronized.
- **Cancellation support.** When `CancellationToken` fires in `SendAsync`, waiting must end cleanly without memory leaks in the dictionaries of pending requests.
- **Standard library only.** No external NuGet packages.

### Architecture

```text
SendAsync(req A) ──┐                                  ┌──→ Task<Response> (A)
SendAsync(req B) ──┼──► [Semaphore] ─► WriteAsync ──► [Server]
SendAsync(req C) ──┘                                  │
                                                       ▼
RunAsync (background) ◄─────────────── ReadAsync ◄────┘
        │
        └──► Match by Id ─► Complete waiting SendAsync
```

1. **Sending (`SendAsync`):** The request is registered in a thread-safe store before network transmission, sent via `INetworkAdapter` (with write synchronization), then asynchronously waits for its own response.
2. **Reading (`RunAsync`):** Runs in the background, reads incoming packets via `ReadAsync`, and by `Id` dispatches the result to the corresponding waiting `SendAsync`.

### What You Will Learn

- Multiplexing multiple logical streams over a single physical channel.
- Thread-safe correlation of asynchronous requests and responses by identifier.
- Proper use of `TaskCompletionSource<T>` for custom async coordination.
- Cancellation-aware background loops with `await Task.Delay`.

### Running the Smoke Test

```bash
dotnet run --project src/app/Theme06.RequestMultiplexing
```

### Unit Tests

```bash
dotnet test src/tests/app.integration/HWGA.Tests.Integration.csproj --filter "FullyQualifiedName~Theme06.RequestMultiplexing"
```
