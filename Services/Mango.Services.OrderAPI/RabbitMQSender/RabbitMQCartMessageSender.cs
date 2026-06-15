using System.Text;
using Newtonsoft.Json;
using RabbitMQ.Client;

namespace Mango.Services.OrderAPI.RabbitMQSender
{
    public class RabbitMQOrderMessageSender(string hostname = "localhost", string username="guest") : IRabbitMQOrderMessageSender
    {
        private readonly string _hostname = hostname;
        private readonly string _username = username;
        private readonly string _password = username;
        private IConnection? _connection;

        private const string OrderCreated_RewardsUpdateQueue = "RewardsUpdateQueue";
        private const string OrderCreated_EmailUpdateQueue = "EmailUpdateQueue";
        public async Task SendMessage(object message, string exchangeName)
        {
           if(await ConnectionExists()){

            using var channel = await _connection!.CreateChannelAsync();

            // await channel.ExchangeDeclareAsync(exchange:exchangeName, type: ExchangeType.Fanout);
           

            // USING DIRECT
            await channel.ExchangeDeclareAsync(exchangeName, ExchangeType.Direct,false);
            await channel.QueueDeclareAsync(OrderCreated_EmailUpdateQueue,true,false,false,null);
            await channel.QueueDeclareAsync(OrderCreated_RewardsUpdateQueue,true,false,false,null);

            await channel.QueueBindAsync(OrderCreated_EmailUpdateQueue, exchangeName, "EmailUpdate");
            await channel.QueueBindAsync(OrderCreated_RewardsUpdateQueue, exchangeName, "RewardsUpdate");
            
            var json = JsonConvert.SerializeObject(message);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(exchange: exchangeName, routingKey: "EmailUpdate", body: body);
            await channel.BasicPublishAsync(exchange: exchangeName, routingKey: "RewardsUpdate", body: body);

           }
        }


        private  async Task CreateConnection()
        {
            try
            {
                 var factory = new ConnectionFactory
            {
                HostName = _hostname,
                UserName = _username,
                Password = _password
            };

            _connection = await factory.CreateConnectionAsync();

            }
            catch (System.Exception)
            {
                
                throw;
            }
        }
    
        private async Task<bool> ConnectionExists()
        {
            if(_connection != null)
            {
                return true;
            }
            await CreateConnection();
            return true;
        }
    }
}