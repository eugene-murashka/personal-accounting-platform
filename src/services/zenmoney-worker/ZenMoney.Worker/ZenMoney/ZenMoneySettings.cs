namespace ZenMoney.Worker.ZenMoneyApi;

public sealed class ZenMoneySettings
{
    public const string SectionName = "ZenMoney";

    public string BaseUrl { get; init; } = "https://api.zenmoney.ru/";

    public string Token { get; init; } = string.Empty;

    public int IntervalMinutes { get; init; } = 5;
}
