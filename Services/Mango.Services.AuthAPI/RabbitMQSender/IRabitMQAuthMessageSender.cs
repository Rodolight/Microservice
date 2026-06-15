namespace Mango.Services.AuthAPI.RabbitMQSender
{
  public interface IRabitMQAuthMessageSender
    {
         Task SendMessage( object message, string queueName);
    }   
}