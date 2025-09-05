using MottuChallenge.Domain.Entities;
using MottuChallenge.Domain.Events;
using MottuChallenge.Infrastructure.Data;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace MottuChallenge.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private IConnection? _connection;
    private IChannel? _channel;

    public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        await InitializeRabbitMQAsync();
        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.ThrowIfCancellationRequested();

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var routingKey = ea.RoutingKey;

                _logger.LogInformation($"Received message with routing key: {routingKey}");

                if (routingKey == nameof(MotorcycleRegisteredEvent))
                {
                    await ProcessMotorcycleRegisteredEvent(message);
                }

                await _channel.BasicAckAsync(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message");
                await _channel.BasicNackAsync(ea.DeliveryTag, false, false);
            }
        };

        await _channel.BasicConsumeAsync(queue: "motorcycle_notifications", autoAck: false, consumer: consumer);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }

    private async Task ProcessMotorcycleRegisteredEvent(string message)
    {
        try
        {
            var motorcycleEvent = JsonSerializer.Deserialize<MotorcycleRegisteredEvent>(message);
            
            if (motorcycleEvent != null && motorcycleEvent.Year == 2024)
            {
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                var notification = new MotorcycleNotification(
                    motorcycleEvent.MotorcycleId,
                    motorcycleEvent.Identifier,
                    motorcycleEvent.Year,
                    $"Motorcycle from year 2024 registered: {motorcycleEvent.Identifier}");

                context.MotorcycleNotifications.Add(notification);
                await context.SaveChangesAsync();

                _logger.LogInformation($"Notification saved for motorcycle {motorcycleEvent.Identifier} from year 2024");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing motorcycle registered event");
            throw;
        }
    }

    private async Task InitializeRabbitMQAsync()
    {
        var factory = new ConnectionFactory()
        {
            HostName = _configuration.GetConnectionString("RabbitMQ") ?? "localhost",
            UserName = _configuration["RabbitMQ:Username"] ?? "guest",
            Password = _configuration["RabbitMQ:Password"] ?? "guest"
        };

        _connection = await factory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();

        var exchangeName = _configuration["RabbitMQ:ExchangeName"] ?? "mottu_events";

        // Declare exchange
        await _channel.ExchangeDeclareAsync(exchange: exchangeName, type: ExchangeType.Topic, durable: true);

        // Declare queue
        await _channel.QueueDeclareAsync(queue: "motorcycle_notifications", durable: true, exclusive: false, autoDelete: false);

        // Bind queue to exchange
        await _channel.QueueBindAsync(queue: "motorcycle_notifications", exchange: exchangeName, routingKey: nameof(MotorcycleRegisteredEvent));

        _logger.LogInformation("RabbitMQ connection initialized");
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel != null)
            await _channel.CloseAsync();
        if (_connection != null)
            await _connection.CloseAsync();
        await base.StopAsync(cancellationToken);
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
