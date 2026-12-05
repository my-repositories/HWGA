using System.Collections.Concurrent;

namespace HWGA.Theme05.Concurrent.HardRequestMultiplexing;

public class RequestProcessor : IRequestProcessor
{
    private readonly INetworkAdapter _network;
    private ConcurrentDictionary<Guid, TaskCompletionSource<Response>> _requests = new();
    private ConcurrentDictionary<Guid, Response> _responses = new();

    public RequestProcessor(INetworkAdapter network)
    {
        _network = network ?? throw new ArgumentNullException(nameof(network));
    }

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            if (!_requests.Any())
            {
                await Task.Delay(100, cancellationToken);
                continue;
            }

            var response = await _network.ReadAsync(cancellationToken);
            _responses[response.Id] = response;

            if (_requests.TryRemove(response.Id, out var tcs))
            {
                tcs.TrySetResult(response);
            }
        }
    }

    public async Task<Response> SendAsync(Request request, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<Response>(
            TaskCreationOptions.RunContinuationsAsynchronously
        );
        _requests[request.Id] = tcs;

        try
        {
            await _network.WriteAsync(request, cancellationToken);
            return await tcs.Task.WaitAsync(cancellationToken);
        }
        finally
        {
            _requests.TryRemove(request.Id, out _);
        }
    }
}
