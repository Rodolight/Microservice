using System.Text;
using Azure.Messaging.ServiceBus;
using Mango.Services.EmailAPI.Message;
using Mango.Services.EmailAPI.Models.Dto;
using Mango.Services.EmailAPI.Services;
using Newtonsoft.Json;

namespace Mango.Services.EmailAPI.Messaging;


public class AzureServiceBusConsumer : IAzureServiceBusConsumer
{
    private readonly string serviceBusConnectionString = string.Empty;
     private readonly string emailCartQueue = string.Empty;
     private readonly string registerUserQueue = string.Empty;
     private readonly string orderCreated_Topic = string.Empty;
     private readonly string orderCreated_Email_Subscription = string.Empty;
     private readonly IConfiguration? _configuration;
    private readonly EmailService _emailService;

    private ServiceBusProcessor? _emailCartPorcessor;
    private ServiceBusProcessor? _registerUserPorcessor;
     private ServiceBusProcessor? _emailOrderPlacedPorcessor;
   

   public AzureServiceBusConsumer(IConfiguration configuration, EmailService emailService){
     _configuration = configuration;
     _emailService = emailService;

     serviceBusConnectionString = _configuration.GetValue<string>("ServiceBusConnectionString")!;
     emailCartQueue = _configuration.GetValue<string>("TopicAndQueueNames:EmailShoppingCartQueue")!;
     registerUserQueue = _configuration.GetValue<string>("TopicAndQueueNames:RegisterUserQueue")!;
     orderCreated_Topic = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic")!;
     orderCreated_Email_Subscription = _configuration.GetValue<string>("TopicAndQueueNames:OrderCreated_Email_Subscription")!;
   
     var client = new ServiceBusClient(serviceBusConnectionString);
     _emailCartPorcessor = client.CreateProcessor(emailCartQueue);
     _registerUserPorcessor = client.CreateProcessor(registerUserQueue);
     _emailOrderPlacedPorcessor = client.CreateProcessor(orderCreated_Topic, orderCreated_Email_Subscription);
   }

    public async Task Start()
    {
        _emailCartPorcessor!.ProcessMessageAsync += OnEmailCartRequestReceived;
        _emailCartPorcessor.ProcessErrorAsync += ErrorHandler;
       await  _emailCartPorcessor!.StartProcessingAsync();

        _registerUserPorcessor!.ProcessMessageAsync += OnEmailRegisterRequestReceived;
        _registerUserPorcessor.ProcessErrorAsync += ErrorHandler;
        await  _registerUserPorcessor!.StartProcessingAsync();

         _emailOrderPlacedPorcessor!.ProcessMessageAsync += OnOrderPlacedRequestReceived;
        _emailOrderPlacedPorcessor.ProcessErrorAsync += ErrorHandler;
        await  _emailOrderPlacedPorcessor!.StartProcessingAsync();
    }


    public async Task Stop()
    {
        await _emailCartPorcessor!.StopProcessingAsync();
        await _emailCartPorcessor.DisposeAsync();

        await _registerUserPorcessor!.StopProcessingAsync();
        await _registerUserPorcessor.DisposeAsync();

        await _emailOrderPlacedPorcessor!.StopProcessingAsync();
        await _emailOrderPlacedPorcessor.DisposeAsync();
    }


    private async Task<Task> ErrorHandler(ProcessErrorEventArgs args)
    {
        Console.WriteLine(args.Exception.ToString());
      
        return Task.CompletedTask;
        
    }

    private async Task OnEmailCartRequestReceived(ProcessMessageEventArgs args)
    {
       var message = args.Message;
       var body = Encoding.UTF8.GetString(message.Body);

       CartDto objMessage = JsonConvert.DeserializeObject<CartDto>(body)!;
       try
       {
        //TODO: try to log email
         await _emailService.EmailCartAndLog(objMessage);
         await args.CompleteMessageAsync(args.Message);
       }
       catch (Exception ex)
       {
        
        Console.WriteLine(ex.Message);
       }
    }

   
    private async Task OnEmailRegisterRequestReceived(ProcessMessageEventArgs args)
    {
        var message = args.Message;
       var body = Encoding.UTF8.GetString(message.Body);

       string email = JsonConvert.DeserializeObject<string>(body)!;
       try
       {
        //TODO: try to log email
         await _emailService.RegisterUserEmailAndLog(email);
         await args.CompleteMessageAsync(args.Message);
       }
       catch (Exception ex)
       {
        
        Console.WriteLine(ex.Message);
       }
    }

     private async Task OnOrderPlacedRequestReceived(ProcessMessageEventArgs args)
    {
       var message = args.Message;
       var body = Encoding.UTF8.GetString(message.Body);

       RewardsMessage objMessage = JsonConvert.DeserializeObject<RewardsMessage>(body)!;
       try
       {
        //TODO: try to log email
         await _emailService.LogOrderPlaced(objMessage);
         await args.CompleteMessageAsync(args.Message);
       }
       catch (Exception ex)
       {
        
        Console.WriteLine(ex.Message);
       }
    }

}
