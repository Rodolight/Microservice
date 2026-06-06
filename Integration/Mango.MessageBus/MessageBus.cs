
using System.Text;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Mango.MessageBus;

public class MessageBus(IConfiguration config) : IMessageBus
{

    public readonly IConfiguration Config  = config;

  
    public async Task PublishMessage(object message, string topic_queue_name)
    {
        string? connectionString = Config.GetConnectionString("DefaultConnection")!;
        
        await using var client = new ServiceBusClient(connectionString);
        ServiceBusSender sender = client.CreateSender(topic_queue_name);
        var jsonMessage = JsonConvert.SerializeObject(message);
        ServiceBusMessage finalMessage = new(Encoding.UTF8.GetBytes(jsonMessage))
        {
          CorrelationId = Guid.NewGuid().ToString() 
        };

        await sender.SendMessageAsync(finalMessage);
        await client.DisposeAsync();
    }
}
