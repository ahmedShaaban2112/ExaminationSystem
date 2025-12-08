using RabbitMQ.Client;
using System.Text;

namespace ExaminationSystem.Service;


public class RabbitMqPublisherService
{
    IConnection _connection;
    IChannel _channel;
    public RabbitMqPublisherService()
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        _connection = factory.CreateConnectionAsync().Result;
        _channel = _connection.CreateChannelAsync().Result;
        // create Exchange
        _channel.ExchangeDeclareAsync("NewFanoutExchange", ExchangeType.Fanout, true, false);
        // create queue
        _channel.QueueDeclareAsync("Queue1",true, false);
        // bind exchange with queue
        _channel.QueueBindAsync("Queue1", "NewFanoutExchange", "Key1");
    }

    public async Task SentMessage(string message)
    {
        var body = Encoding.UTF8.GetBytes(message); 
        await _channel.BasicPublishAsync("NewFanoutExchange", "Key1", body);
    }
}
