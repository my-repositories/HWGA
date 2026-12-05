using HWGA.Core;
using HWGA.Theme05.Concurrent.HardRequestMultiplexing;

namespace HWGA.Theme05.Concurrent.HardRequestMultiplexing;

public class Program(TextWriter output) : BaseProgram(output)
{
    protected override async Task Run(string[]? args = null)
    {
        var adapter = new NetworkAdapterSimple();
        var processor = new RequestProcessor(adapter);
        var cts = new CancellationTokenSource();

        // Запускаем фоновый цикл чтения ответов
        var readTask = Task.Run(() => processor.RunAsync(cts.Token));

        var ids = new[]
        {
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Guid.Parse("33333333-3333-3333-3333-333333333333"),
        };

        Random.Shared.Shuffle(ids);

        // Отправляем все запросы одновременно — один канал, много запросов
        var tasks = ids.Select(id => processor.SendAsync(new Request(id, "getProfileById"), cts.Token))
            .ToArray();

        var responses = await Task.WhenAll(tasks);

        await Output.WriteLineAsync($"Получено {responses.Length} ответов:");
        foreach (var (id, resp) in ids.Zip(responses))
        {
            await Output.WriteLineAsync($"  {id} → {resp.UserName}");
        }

        cts.Cancel();
        try { await readTask; }
        catch (OperationCanceledException) { }
    }
}
