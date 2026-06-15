using System.Text;
using Mango.Services.EmailAPI.Message;
using Mango.Services.EmailAPI.Models.Dto;
using Mango.Services.EmailAPI.Services;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Mango.Services.EmailAPI.Messaging
{
    public class RabbitMQOrderConsumer(IConfiguration configuration, EmailService emailService) : BackgroundService
    {
        private readonly EmailService _emailService = emailService;
        private readonly IConfiguration _configuration = configuration;
        private IChannel? _channel;
     
        private const string OrderCreated_EmailUpdateQueue = "EmailUpdateQueue";

        private readonly string ExchangeName = configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic")!;

        private async Task ConfigureRabbitMQ()
        {
           // For direct
          // ExchangeName = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic")!;

          var factory = new ConnectionFactory {HostName = "localhost", UserName = "guest",Password = "guest"};
           var _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();
           await _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Direct);

           // declare a server-named queue
        //    QueueDeclareOk queueDeclareResult  = await _channel.QueueDeclareAsync();
        //    queueName = queueDeclareResult.QueueName;
        //    await _channel.QueueBindAsync(queue: queueName, exchange: _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic")!, routingKey: string.Empty);

          await  _channel.QueueDeclareAsync(OrderCreated_EmailUpdateQueue,true,false,false,null);
          await _channel.QueueBindAsync(queue: OrderCreated_EmailUpdateQueue,  exchange: ExchangeName, routingKey: "EmailUpdate");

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
               
                await _emailService.LogOrderPlaced(rewardsMessage);
                await _channel!.BasicAckAsync(ea.DeliveryTag,false);
                
            };

            await _channel!.BasicConsumeAsync(OrderCreated_EmailUpdateQueue, autoAck: true, consumer: consumer);
            
        }
    }
}