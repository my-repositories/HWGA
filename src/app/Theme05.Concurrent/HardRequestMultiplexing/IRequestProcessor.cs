namespace HWGA.Theme05.Concurrent.HardRequestMultiplexing;

public interface IRequestProcessor
{
    /// <summary>
    /// ❗ Upon CancellationToken cancellation it is not guaranteed
    /// ❗ that the request will not be sent to the server.
    /// </summary>
    Task<Response> SendAsync(Request request, CancellationToken cancellationToken);

    /// <summary>Helper method. Guaranteed to be called exactly once at startup.</summary>
    Task RunAsync(CancellationToken cancellationToken);
}
