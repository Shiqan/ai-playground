using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateEmptyApplicationBuilder(settings: null);

builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

builder.Services.AddHttpClient<HttpClient>("FundaAPI", client =>
{
    client.BaseAddress = new Uri("https://listing-detail-page.funda.io/api/v4/listing/en/tinyId/");
    client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("mcp-server", "1.0"));
})
.AddStandardResilienceHandler();

builder.Services.AddSingleton<HttpClient>(provider => provider.GetRequiredService<IHttpClientFactory>().CreateClient("FundaAPI"));
builder.Services.AddSingleton<McpServer.Tools.ListingTools>();

var app = builder.Build();

app.Run();
