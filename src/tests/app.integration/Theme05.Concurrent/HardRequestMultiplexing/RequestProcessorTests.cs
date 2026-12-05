using FluentAssertions;
using HWGA.Theme05.Concurrent.HardRequestMultiplexing;

namespace HWGA.Theme05.Concurrent.HardRequestMultiplexing.Tests.Integration;

public class RequestProcessorTests : IAsyncLifetime
{
    private readonly NetworkAdapterSimple _adapter = new();
    private readonly RequestProcessor _processor;
    private readonly CancellationTokenSource _cts = new();
    private Task? _runTask;

    public RequestProcessorTests()
    {
        _processor = new RequestProcessor(_adapter);
    }

    public Task InitializeAsync()
    {
        _runTask = Task.Run(() => _processor.RunAsync(_cts.Token));
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _cts.Cancel();
        if (_runTask != null)
        {
            try
            {
                await _runTask;
            }
            catch (OperationCanceledException)
            {
                // Normal termination on token cancellation
            }
        }
        _cts.Dispose();
    }

    [Fact]
    public async Task SendAsync_ReturnsCorrectResponse_ForSingleRequest()
    {
        // Arrange
        var id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var request = new Request(id, "getProfileById");

        // Act
        var response = await _processor.SendAsync(request, _cts.Token);

        // Assert
        response.Id.Should().Be(id);
    }

    [Fact]
    public async Task SendAsync_ReturnsCorrectResponse_ForMultipleConcurrentRequests()
    {
        // Arrange
        var ids = new[]
        {
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Guid.Parse("33333333-3333-3333-3333-333333333333"),
        };
        Random.Shared.Shuffle(ids);

        var requests = ids.Select(id => new Request(id, "getProfileById")).ToArray();

        // Act
        var tasks = requests.Select(r => _processor.SendAsync(r, _cts.Token)).ToArray();
        var responses = await Task.WhenAll(tasks);

        // Assert
        var responseIds = responses.Select(r => r.Id).OrderBy(x => x).ToArray();
        var expectedIds = ids.OrderBy(x => x).ToArray();
        responseIds.Should().Equal(expectedIds);
    }

    [Fact]
    public async Task SendAsync_ResponseIdMatchesRequest_ForEachParallelCall()
    {
        // Arrange
        var ids = new[]
        {
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
        };
        Random.Shared.Shuffle(ids);

        // Act
        var tasks = ids.Select(id =>
                _processor.SendAsync(new Request(id, "getProfileById"), _cts.Token)
            )
            .ToArray();
        var responses = await Task.WhenAll(tasks);

        // Assert — each response must correspond to its request
        foreach (var id in ids)
        {
            responses.Should().Contain(r => r.Id == id, $"No response for request {id}");
        }
    }
}
