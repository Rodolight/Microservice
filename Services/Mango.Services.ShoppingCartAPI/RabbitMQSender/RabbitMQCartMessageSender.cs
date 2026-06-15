using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using RabbitMQ.Client;

namespace Mango.Services.ShoppingCartAPI.RabbitMQSender
{
    public class RabbitMQCartMessageSender(string hostname = "localhost", string username="guest") : IRabbitMQCartMessageSender
    {
        private readonly string _hostname = hostname;
        private readonly string _username = username;
        private readonly string _password = username;
        private IConnection? _connection;
        public async Task SendMessage(object message, string queueName)
        {
           if(await ConnectionExists()){

            using var channel = await _connection!.CreateChannelAsync();

            await channel.QueueDeclareAsync(queueName,true,false,false,null);
            var json = JsonConvert.SerializeObject(message);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: queueName, body: body);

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