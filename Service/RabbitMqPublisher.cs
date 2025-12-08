using ExaminationSystem.Models;
using ExaminationSystem.Service.Contracts;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Runtime;

namespace ExaminationSystem.Service
{
    public class RabbitMqPublisher : IRabbitMqPublisher, IAsyncDisposable
    {
        private readonly RabbitMqSettings _rabbitMqSettings;
        private readonly IConnection _connection;
        private readonly IChannel _channel;
        private readonly SemaphoreSlim _semaphore;
        private readonly SemaphoreSlim _channelLock = new(1, 1);

        public RabbitMqPublisher(IOptions<RabbitMqSettings> options)
        {
            _rabbitMqSettings = options.Value;

            var factory = new ConnectionFactory
            {
                HostName = _rabbitMqSettings.Host,
                UserName = _rabbitMqSettings.UserName,
                Password = _rabbitMqSettings.Password,
            };

            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
            _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

          //  InitializeChannelAsync().GetAwaiter().GetResult();
        }


        public Task PublishAsync<T>(T message, string? routingKey = null)
        {
            throw new NotImplementedException();
        }

        public Task PublishAsync(string message, string? routingKey = null)
        {
            throw new NotImplementedException();
        }

        public ValueTask DisposeAsync()
        {
            throw new NotImplementedException();
        }
    }
}
