namespace ExaminationSystem.Service.Contracts
{
    public interface IRabbitMqPublisher
    {
        Task PublishAsync<T>(T message, string? routingKey = null);
        Task PublishAsync(string message, string? routingKey = null);
    }
}
