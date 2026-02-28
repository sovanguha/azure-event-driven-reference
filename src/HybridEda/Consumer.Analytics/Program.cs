using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Consumer.Analytics;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<AnalyticsConsumer>();

await builder.Build().RunAsync();