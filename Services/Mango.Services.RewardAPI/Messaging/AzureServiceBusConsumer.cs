using System.Runtime.CompilerServices;
using System.Text;
using Azure.Messaging.ServiceBus;
using Mango.Services.RewardAPI.Message;
using Mango.Services.RewardAPI.Services;
using Microsoft.VisualBasic;
using Newtonsoft.Json;

namespace Mango.Services.RewardAPI.Messaging;


public class AzureServiceBusConsumer : IAzureServiceBusConsumer
{
    private readonly string serviceBusConnectionString = string.Empty;
     private readonly string orderCreatedTopic = string.Empty;
     private readonly string orderCreatedRewardSubscription = string.Empty;
     private readonly IConfiguration? _configuration;
    private readonly RewardService _rewardService;

     private ServiceBusProcessor? _rewardPorcessor;
   

   public AzureServiceBusConsumer(IConfiguration configuration, RewardService rewardService){
     _configuration = configuration;
     _rewardService = rewardService;

     serviceBusConnectionString = _configuration.GetValue<string>("ServiceBusConnectionString")!;
     orderCreatedTopic = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic")!;
     orderCreatedRewardSubscription = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreated_Rewards_Subscription")!;
   
     var client = new ServiceBusClient(serviceBusConnectionString);
     _rewardPorcessor = client.CreateProcessor(orderCreatedTopic, orderCreatedRewardSubscription);

   }

    public async Task Start()
    {
        _rewardPorcessor!.ProcessMessageAsync += OnNewOrderRewardRequestReceived;
        _rewardPorcessor.ProcessErrorAsync += ErrorHandler;
       await  _rewardPorcessor!.StartProcessingAsync();

    }


    public async Task Stop()
    {
        await _rewardPorcessor!.StopProcessingAsync();
        await _rewardPorcessor.DisposeAsync();
    }


    private async Task <Task> ErrorHandler(ProcessErrorEventArgs args)
    {
        try
        {
            Console.WriteLine(args.Exception.ToString());
           return Task.CompletedTask;
        }
        catch (System.Exception)
        {
            
            throw;
        }
        
       
    }

    private async Task OnNewOrderRewardRequestReceived(ProcessMessageEventArgs args)
    {
       var message = args.Message;
       var body = Encoding.UTF8.GetString(message.Body);

       RewardsMessage objMessage = JsonConvert.DeserializeObject<RewardsMessage>(body)!;
       try
       {
        //TODO: try to log email
         await _rewardService.UpdateRewards(objMessage);
         await args.CompleteMessageAsync(args.Message);
       }
       catch (Exception ex)
       {
        
        Console.WriteLine(ex.Message);
       }
    }

}
