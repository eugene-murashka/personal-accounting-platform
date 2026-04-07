using System.Net.Http.Json;

namespace ZenMoney.Worker.ZenMoneyApi;

public sealed class ZenMoneyClient(HttpClient httpClient)
{
    public async Task<DiffResponse?> GetDiffAsync(
        long currentClientTimestamp,
        long serverTimestamp,
        CancellationToken cancellationToken)
    {
        var body = new DiffRequest
        {
            CurrentClientTimestamp = currentClientTimestamp,
            ServerTimestamp = serverTimestamp
        };

        using var response = await httpClient.PostAsJsonAsync(
            "v8/diff/",
            body,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<DiffResponse>(cancellationToken: cancellationToken);
    }
}
