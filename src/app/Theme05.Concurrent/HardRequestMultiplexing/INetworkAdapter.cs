namespace HWGA.Theme05.Concurrent.HardRequestMultiplexing;

/// <summary>
/// A single multiplexed connection to a remote server.
/// ❗ Responses may arrive in arbitrary order with arbitrary delays.
/// ❗ INetworkAdapter is not thread-safe.
/// </summary>
public interface INetworkAdapter
{
    Task WriteAsync(Request request, CancellationToken cancellationToken);
    Task<Response> ReadAsync(CancellationToken cancellationToken);
}
