using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Worker.Payment;

public sealed class ServiceBusConsumer : BackgroundService
{
    private readonly ServiceBusProcessor _processor;
    private readonly PaymentHandler _handler;
    private readonly ILogger<ServiceBusConsumer> _logger;

    public ServiceBusConsumer(ServiceBusProcessor processor, PaymentHandler handler, ILogger<ServiceBusConsumer> logger)
    {
        _processor = processor;
        _handler = handler;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor.ProcessMessageAsync += OnMessage;
        _processor.ProcessErrorAsync += OnError;

        _logger.LogInformation("Payment worker starting...");
        await _processor.StartProcessingAsync(stoppingToken);

        // Keep running
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task OnMessage(ProcessMessageEventArgs args)
    {
        try
        {
            await _handler.HandleAsync(args, args.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception in message handler.");
            // Let Service Bus retry; if max delivery count exceeded, it goes to DLQ.
            throw;
        }
    }

    private Task OnError(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Service Bus error. Source={Source}", args.ErrorSource);
        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _processor.StopProcessingAsync(cancellationToken);
        await _processor.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}