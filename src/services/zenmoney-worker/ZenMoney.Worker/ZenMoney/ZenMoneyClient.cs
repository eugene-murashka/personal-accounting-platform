using System.Net.Http.Json;
using System.Text.Json;

namespace ZenMoney.Worker.ZenMoneyApi;

public sealed class ZenMoneyClient(HttpClient httpClient, ILogger<ZenMoneyClient> logger)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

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

        var payload = await response.Content.ReadAsStringAsync(cancellationToken);

        try
        {
            return JsonSerializer.Deserialize<DiffResponse>(payload, SerializerOptions);
        }
        catch (JsonException ex)
        {
            var previewLength = Math.Min(payload.Length, 1200);
            var payloadPreview = payload[..previewLength];

            logger.LogError(
                ex,
                "Failed to parse ZenMoney diff payload. Path={Path}; Line={LineNumber}; BytePosition={BytePosition}; PayloadPreview={PayloadPreview}",
                ex.Path,
                ex.LineNumber,
                ex.BytePositionInLine,
                payloadPreview);

            throw;
        }
    }
}
