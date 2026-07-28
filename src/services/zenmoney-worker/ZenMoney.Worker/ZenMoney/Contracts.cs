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

    [JsonPropertyName("instrument")]
    public List<InstrumentDto> Instrument { get; init; } = [];

    [JsonPropertyName("country")]
    public List<CountryDto> Country { get; init; } = [];

    [JsonPropertyName("company")]
    public List<CompanyDto> Company { get; init; } = [];

    [JsonPropertyName("user")]
    public List<UserDto> User { get; init; } = [];

    [JsonPropertyName("account")]
    public List<AccountDto> Account { get; init; } = [];

    [JsonPropertyName("tag")]
    public List<TagDto> Tag { get; init; } = [];

    [JsonPropertyName("budget")]
    public List<BudgetDto> Budget { get; init; } = [];

    [JsonPropertyName("merchant")]
    public List<MerchantDto> Merchant { get; init; } = [];

    [JsonPropertyName("reminder")]
    public List<ReminderDto> Reminder { get; init; } = [];

    [JsonPropertyName("reminderMarker")]
    public List<ReminderMarkerDto> ReminderMarker { get; init; } = [];

    [JsonPropertyName("transaction")]
    public List<TransactionDto> Transaction { get; init; } = [];
}

public sealed class InstrumentDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("shortTitle")]
    public string ShortTitle { get; init; } = string.Empty;

    [JsonPropertyName("symbol")]
    public string Symbol { get; init; } = string.Empty;

    [JsonPropertyName("rate")]
    public decimal Rate { get; init; }

    [JsonPropertyName("changed")]
    public long Changed { get; init; }
}

public sealed class CountryDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("currency")]
    public int Currency { get; init; }

    [JsonPropertyName("domain")]
    public string Domain { get; init; } = string.Empty;
}

public sealed class CompanyDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("www")]
    public string? Www { get; init; }

    [JsonPropertyName("country")]
    [JsonConverter(typeof(FlexibleStringJsonConverter))]
    public string? Country { get; init; }

    [JsonPropertyName("fullTitle")]
    public string? FullTitle { get; init; }

    [JsonPropertyName("changed")]
    public long Changed { get; init; }

    [JsonPropertyName("deleted")]
    public bool Deleted { get; init; }

    [JsonPropertyName("countryCode")]
    public string? CountryCode { get; init; }
}

public sealed class UserDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("country")]
    public int Country { get; init; }

    [JsonPropertyName("login")]
    public string Login { get; init; } = string.Empty;

    [JsonPropertyName("parent")]
    public int? Parent { get; init; }

    [JsonPropertyName("countryCode")]
    public string CountryCode { get; init; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    [JsonPropertyName("changed")]
    public long Changed { get; init; }

    [JsonPropertyName("currency")]
    public int Currency { get; init; }

    [JsonPropertyName("paidTill")]
    public long PaidTill { get; init; }

    [JsonPropertyName("monthStartDay")]
    public int MonthStartDay { get; init; }

    [JsonPropertyName("isForecastEnabled")]
    public bool IsForecastEnabled { get; init; }

    [JsonPropertyName("planBalanceMode")]
    public string? PlanBalanceMode { get; init; }

    [JsonPropertyName("planSettings")]
    public string? PlanSettings { get; init; }

    [JsonPropertyName("subscription")]
    public string? Subscription { get; init; }

    [JsonPropertyName("subscriptionRenewalDate")]
    public string? SubscriptionRenewalDate { get; init; }
}

public sealed class AccountDto
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("user")]
    public int User { get; init; }

    [JsonPropertyName("instrument")]
    public int Instrument { get; init; }

    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("role")]
    public string? Role { get; init; }

    [JsonPropertyName("private")]
    public bool Private { get; init; }

    [JsonPropertyName("savings")]
    public bool Savings { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("inBalance")]
    public bool InBalance { get; init; }

    [JsonPropertyName("creditLimit")]
    public decimal? CreditLimit { get; init; }

    [JsonPropertyName("startBalance")]
    public decimal StartBalance { get; init; }

    [JsonPropertyName("balance")]
    public decimal Balance { get; init; }

    [JsonPropertyName("company")]
    public int? Company { get; init; }

    [JsonPropertyName("archive")]
    public bool Archive { get; init; }

    [JsonPropertyName("enableCorrection")]
    public bool EnableCorrection { get; init; }

    [JsonPropertyName("balanceCorrectionType")]
    public string? BalanceCorrectionType { get; init; }

    [JsonPropertyName("startDate")]
    public string? StartDate { get; init; }

    [JsonPropertyName("capitalization")]
    public bool? Capitalization { get; init; }

    [JsonPropertyName("percent")]
    public decimal? Percent { get; init; }

    [JsonPropertyName("changed")]
    public long Changed { get; init; }

    [JsonPropertyName("syncID")]
    public List<string>? SyncId { get; init; }

    [JsonPropertyName("enableSMS")]
    public bool? EnableSms { get; init; }

    [JsonPropertyName("endDateOffset")]
    public int? EndDateOffset { get; init; }

    [JsonPropertyName("endDateOffsetInterval")]
    public string? EndDateOffsetInterval { get; init; }

    [JsonPropertyName("payoffStep")]
    public int? PayoffStep { get; init; }

    [JsonPropertyName("payoffInterval")]
    public string? PayoffInterval { get; init; }
}

public sealed class TagDto
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("user")]
    public int? User { get; init; }

    [JsonPropertyName("changed")]
    public long Changed { get; init; }

    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    [JsonPropertyName("budgetIncome")]
    public bool BudgetIncome { get; init; }

    [JsonPropertyName("budgetOutcome")]
    public bool BudgetOutcome { get; init; }

    [JsonPropertyName("required")]
    public bool? Required { get; init; }

    [JsonPropertyName("archive")]
    public bool? Archive { get; init; }

    [JsonPropertyName("showIncome")]
    public bool ShowIncome { get; init; }

    [JsonPropertyName("showOutcome")]
    public bool ShowOutcome { get; init; }

    [JsonPropertyName("color")]
    public long? Color { get; init; }

    [JsonPropertyName("picture")]
    public string? Picture { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("parent")]
    public string? Parent { get; init; }

    [JsonPropertyName("staticId")]
    public string? StaticId { get; init; }
}

public sealed class BudgetDto
{
    [JsonPropertyName("user")]
    public int User { get; init; }

    [JsonPropertyName("changed")]
    public long Changed { get; init; }

    [JsonPropertyName("date")]
    public string Date { get; init; } = string.Empty;

    [JsonPropertyName("tag")]
    public string Tag { get; init; } = string.Empty;

    [JsonPropertyName("income")]
    public decimal Income { get; init; }

    [JsonPropertyName("outcome")]
    public decimal Outcome { get; init; }

    [JsonPropertyName("incomeLock")]
    public bool IncomeLock { get; init; }

    [JsonPropertyName("outcomeLock")]
    public bool OutcomeLock { get; init; }

    [JsonPropertyName("isIncomeForecast")]
    public bool IsIncomeForecast { get; init; }

    [JsonPropertyName("isOutcomeForecast")]
    public bool IsOutcomeForecast { get; init; }
}

public sealed class MerchantDto
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("user")]
    public int User { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("changed")]
    public long Changed { get; init; }
}

public sealed class ReminderDto
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("user")]
    public int User { get; init; }

    [JsonPropertyName("income")]
    public decimal Income { get; init; }

    [JsonPropertyName("outcome")]
    public decimal Outcome { get; init; }

    [JsonPropertyName("changed")]
    public long Changed { get; init; }

    [JsonPropertyName("incomeInstrument")]
    public int? IncomeInstrument { get; init; }

    [JsonPropertyName("outcomeInstrument")]
    public int? OutcomeInstrument { get; init; }

    [JsonPropertyName("step")]
    public int? Step { get; init; }

    [JsonPropertyName("points")]
    public List<int>? Points { get; init; }

    [JsonPropertyName("tag")]
    public List<string>? Tag { get; init; }

    [JsonPropertyName("startDate")]
    public string StartDate { get; init; } = string.Empty;

    [JsonPropertyName("endDate")]
    public string? EndDate { get; init; }

    [JsonPropertyName("notify")]
    public bool Notify { get; init; }

    [JsonPropertyName("interval")]
    public string? Interval { get; init; }

    [JsonPropertyName("incomeAccount")]
    public string? IncomeAccount { get; init; }

    [JsonPropertyName("outcomeAccount")]
    public string? OutcomeAccount { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("payee")]
    public string? Payee { get; init; }

    [JsonPropertyName("merchant")]
    public string? Merchant { get; init; }
}

public sealed class ReminderMarkerDto
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("user")]
    public int User { get; init; }

    [JsonPropertyName("date")]
    public string Date { get; init; } = string.Empty;

    [JsonPropertyName("income")]
    public decimal Income { get; init; }

    [JsonPropertyName("outcome")]
    public decimal Outcome { get; init; }

    [JsonPropertyName("changed")]
    public long Changed { get; init; }

    [JsonPropertyName("incomeInstrument")]
    public int? IncomeInstrument { get; init; }

    [JsonPropertyName("outcomeInstrument")]
    public int? OutcomeInstrument { get; init; }

    [JsonPropertyName("state")]
    public string State { get; init; } = string.Empty;

    [JsonPropertyName("isForecast")]
    public bool? IsForecast { get; init; }

    [JsonPropertyName("reminder")]
    public string? Reminder { get; init; }

    [JsonPropertyName("incomeAccount")]
    public string? IncomeAccount { get; init; }

    [JsonPropertyName("outcomeAccount")]
    public string? OutcomeAccount { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("payee")]
    public string? Payee { get; init; }

    [JsonPropertyName("merchant")]
    public string? Merchant { get; init; }

    [JsonPropertyName("notify")]
    public bool Notify { get; init; }

    [JsonPropertyName("tag")]
    public List<string>? Tag { get; init; }
}

public sealed class TransactionDto
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    [JsonPropertyName("user")]
    public int User { get; init; }

    [JsonPropertyName("date")]
    public string Date { get; init; } = string.Empty;

    [JsonPropertyName("income")]
    public decimal Income { get; init; }

    [JsonPropertyName("outcome")]
    public decimal Outcome { get; init; }

    [JsonPropertyName("changed")]
    public long Changed { get; init; }

    [JsonPropertyName("incomeInstrument")]
    public int? IncomeInstrument { get; init; }

    [JsonPropertyName("outcomeInstrument")]
    public int? OutcomeInstrument { get; init; }

    [JsonPropertyName("created")]
    public long Created { get; init; }

    [JsonPropertyName("originalPayee")]
    public string? OriginalPayee { get; init; }

    [JsonPropertyName("deleted")]
    public bool Deleted { get; init; }

    [JsonPropertyName("viewed")]
    public bool? Viewed { get; init; }

    [JsonPropertyName("hold")]
    public bool? Hold { get; init; }

    [JsonPropertyName("qrCode")]
    public string? QrCode { get; init; }

    [JsonPropertyName("source")]
    public string? Source { get; init; }

    [JsonPropertyName("incomeAccount")]
    public string? IncomeAccount { get; init; }

    [JsonPropertyName("outcomeAccount")]
    public string? OutcomeAccount { get; init; }

    [JsonPropertyName("tag")]
    public List<string>? Tag { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("payee")]
    public string? Payee { get; init; }

    [JsonPropertyName("opIncome")]
    public decimal? OpIncome { get; init; }

    [JsonPropertyName("opOutcome")]
    public decimal? OpOutcome { get; init; }

    [JsonPropertyName("opIncomeInstrument")]
    public int? OpIncomeInstrument { get; init; }

    [JsonPropertyName("opOutcomeInstrument")]
    public int? OpOutcomeInstrument { get; init; }

    [JsonPropertyName("latitude")]
    public decimal? Latitude { get; init; }

    [JsonPropertyName("longitude")]
    public decimal? Longitude { get; init; }

    [JsonPropertyName("merchant")]
    public string? Merchant { get; init; }

    [JsonPropertyName("incomeBankID")]
    public string? IncomeBankId { get; init; }

    [JsonPropertyName("outcomeBankID")]
    public string? OutcomeBankId { get; init; }

    [JsonPropertyName("reminderMarker")]
    public string? ReminderMarker { get; init; }

    [JsonPropertyName("mcc")]
    public int? Mcc { get; init; }
}
