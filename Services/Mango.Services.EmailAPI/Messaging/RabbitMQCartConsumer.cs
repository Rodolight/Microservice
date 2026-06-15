using System.Text;
using Mango.Services.EmailAPI.Models.Dto;
using Mango.Services.EmailAPI.Services;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Mango.Services.EmailAPI.Messaging
{
    public class RabbitMQCartConsumer(IConfiguration configuration, EmailService emailService) : BackgroundService
    {
        private readonly EmailService _emailService = emailService;
        private readonly IConfiguration _configuration = configuration;
        private IChannel? _channel;
        
        private async Task ConfigureRabbitMQ()
        {
          var factory = new ConnectionFactory {HostName = "localhost", UserName = "guest",Password = "guest"};
           var _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();
           await _channel.QueueDeclareAsync(_configuration.GetValue<string>("TopicAndQueueNames:EmailShoppingCartQueue")!,true,false,false,null);
         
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
                CartDto cartDto = JsonConvert.DeserializeObject<CartDto>(message)!;
               
                await _emailService.EmailCartAndLog(cartDto);
                await _channel!.BasicAckAsync(ea.DeliveryTag,false);
                
            };

            await _channel!.BasicConsumeAsync(_configuration.GetValue<string>("TopicAndQueueNames:EmailShoppingCartQueue")!,true, consumer);
            
        }
    }
}