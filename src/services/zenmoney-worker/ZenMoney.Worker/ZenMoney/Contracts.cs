using System.Text.Json.Serialization;

namespace ZenMoney.Worker.ZenMoneyApi;

public sealed class DiffRequest
{
    [JsonPropertyName("currentClientTimestamp")]
    public long CurrentClientTimestamp { get; init; }

    [JsonPropertyName("serverTimestamp")]
    public long ServerTimestamp { get; init; }
}

public sealed class DiffResponse
{
    [JsonPropertyName("serverTimestamp")]
    public long ServerTimestamp { get; init; }
}
