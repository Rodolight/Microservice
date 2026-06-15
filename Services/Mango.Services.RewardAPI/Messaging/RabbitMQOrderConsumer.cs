using System.Text;
using Mango.Services.RewardAPI.Message;
using Mango.Services.RewardAPI.Services;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Mango.Services.RewardAPI.Messaging
{
    public class RabbitMQOrderConsumer(IConfiguration configuration, RewardService rewardService) : BackgroundService
    {
        private readonly RewardService _rewardService = rewardService;
        private readonly IConfiguration _configuration = configuration;
        private IChannel? _channel;

        private const string OrderCreated_RewardsUpdateQueue = "RewardsUpdateQueue";
        private readonly string ExchangeName = configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic")!;

        private async Task ConfigureRabbitMQ()
        {
          var factory = new ConnectionFactory {HostName = "localhost", UserName = "guest",Password = "guest"};
           var _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();
           await _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Direct);
           
           // declare a server-named queue for Famout
           //QueueDeclareOk queueDeclareResult  = await _channel.QueueDeclareAsync();
           //queueName = queueDeclareResult.QueueName;
          // await _channel.QueueBindAsync(queue: queueName, exchange: _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic")!, routingKey: string.Empty);

           // For direct Only
            await _channel.QueueDeclareAsync(OrderCreated_RewardsUpdateQueue,true, false, false,null);

            await _channel.QueueBindAsync(queue: OrderCreated_RewardsUpdateQueue, exchange: ExchangeName, routingKey: "RewardsUpdate");

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await ConfigureRabbitMQ();

            stoppingToken.ThrowIfCancellationRequested();

            var consumer = new AsyncEventingBasicConsumer(_channel!);
            
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                RewardsMessage rewardsMessage  = JsonConvert.DeserializeObject<RewardsMessage>(message)!;
               
                await _rewardService.UpdateRewards(rewardsMessage);
                await _channel!.BasicAckAsync(ea.DeliveryTag,false);
                
            };

            await _channel!.BasicConsumeAsync(OrderCreated_RewardsUpdateQueue, autoAck: true, consumer: consumer);
            
        }
    }
}