using ZenMoney.Worker;
using ZenMoney.Worker.ZenMoneyApi;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<ZenMoneySettings>(
    builder.Configuration.GetSection(ZenMoneySettings.SectionName));

builder.Services.AddHttpClient<ZenMoneyClient>((serviceProvider, client) =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<ZenMoneySettings>>().Value;

    client.BaseAddress = new Uri(settings.BaseUrl);
    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", settings.Token);
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
