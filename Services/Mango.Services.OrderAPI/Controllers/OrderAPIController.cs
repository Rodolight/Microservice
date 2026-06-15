using AutoMapper;
using Mango.MessageBus;
using Mango.Services.OrderAPI.Data;
using Mango.Services.OrderAPI.Models;
using Mango.Services.OrderAPI.Models.Dto;
using Mango.Services.OrderAPI.RabbitMQSender;
using Mango.Services.OrderAPI.Services.IServices;
using Mango.Services.OrderAPI.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace Mango.Services.OrderAPI.Controllers
{
    [Route("api/order")]
    [ApiController]
    public class OrderAPIController(IMapper mapper, AppDbContext db, IConfiguration configuration,
                                    IProductService productService, IMessageBus messageBus) : ControllerBase
    {
        private readonly ResponseDto _response = new();
        private readonly IMapper _mapper = mapper;
        private readonly AppDbContext _db = db;
        private  readonly IProductService _productService = productService;
        private readonly IMessageBus _messageBus = messageBus;
        private readonly IConfiguration _configuration = configuration;

        [Authorize]
        [HttpGet("GetOrders")]
        public ResponseDto? Get(string? userId = "")
        {
            try
            {
                IEnumerable<OrderHeader> objList;

                if (User.IsInRole(SD.RoleAdmin))
                {
                    objList = [.. _db.OrderHeaders.Include(u => u.OrderDetails).OrderByDescending(u => u.OrderHeaderId)];
                }
                else
                {
                     objList = [.. _db.OrderHeaders.Include(u => u.OrderDetails).Where(u => u.UserId == userId).OrderByDescending(u => u.OrderHeaderId)];
                }
                _response.Result = _mapper.Map<IEnumerable<OrderHeaderDto>>(objList);
            }
            catch (Exception ex)
            {
                
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }


        [Authorize]
        [HttpGet("GetOrder/{id:int}")]
        public ResponseDto? Get(int id)
        {
            try
            {
                OrderHeader orderHeader =  _db.OrderHeaders.Include(u => u.OrderDetails).First(u => u.OrderHeaderId == id);
                _response.Result = _mapper.Map<OrderHeaderDto>(orderHeader);
            }
            catch (Exception ex)
            {
                
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }


        [Authorize]
        [HttpPost("CreateOrder")]
        public async Task<ResponseDto> CreateOrder([FromBody] CartDto cartDto)
        {
            try
            {
                OrderHeaderDto orderHeaderDto = _mapper.Map<OrderHeaderDto>(cartDto.CartHeader);
                orderHeaderDto.OrderTime = DateTime.Now;
                orderHeaderDto.OrderStatus =  SD.Status_Pending;
                orderHeaderDto.OrderDetails = _mapper.Map<IEnumerable<OrderDetailsDto>>(cartDto.CartDetails);

                OrderHeader orderCreated =  _db.OrderHeaders.Add(_mapper.Map<OrderHeader>(orderHeaderDto)).Entity;
                await _db.SaveChangesAsync();

                orderHeaderDto.OrderHeaderId = orderCreated.OrderHeaderId;
                _response.Result = orderHeaderDto;
            }
            catch (Exception ex)
            {
                
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        } 
   
        [Authorize]
        [HttpPost("CreateStripeSession")]
        public async Task<ResponseDto> CreateStripeSession ([FromBody] StripeRequestDto stripeRequestDto)
        {
            try
            {
    
                    var options = new SessionCreateOptions
                    {
                        SuccessUrl = stripeRequestDto.ApprovedUrl,
                        CancelUrl = stripeRequestDto.CancelUrl,
                        LineItems = [],
                    
                        Mode = "payment",
                    };

                     var DiscountsObj = new List<SessionDiscountOptions>()
                     {
                         new() {
                             Coupon = stripeRequestDto.OrderHeader!.CouponCode
                         }
                     };
                    
                    foreach (var item in stripeRequestDto.OrderHeader!.OrderDetails!)
                    {
                       var sessionLineItem = new SessionLineItemOptions
                       {
                         PriceData = new SessionLineItemPriceDataOptions
                         {
                             UnitAmount = (long)(item.Price*100), // 20.99 ->2099
                             Currency ="usd",
                             ProductData = new SessionLineItemPriceDataProductDataOptions
                             {
                                 Name = item.Product!.Name
                             }
    
                         },
                         Quantity = item.Count  
                       }; 

                       options.LineItems.Add(sessionLineItem);
                    }

                    if (stripeRequestDto.OrderHeader.Discount > 0)
                    {
                        options.Discounts = DiscountsObj;
                    }
                    var service = new SessionService();
                    Session session = service.Create(options);
                    stripeRequestDto.StripeSessionUrl = session.Url;
                    OrderHeader orderHeader = _db.OrderHeaders.First(u => u.OrderHeaderId == stripeRequestDto.OrderHeader.OrderHeaderId);
                    orderHeader.StripeSessionId =  session.Id;
                    await _db.SaveChangesAsync();
                    _response.Result = stripeRequestDto;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Result =  ex.Message;
            }
            return _response;
        }
   
        [HttpPost("ValidateStripeSession")]
        public async Task<ResponseDto> ValidateStripeSession ([FromBody] int orderHeaderId)
        {
            try
            {
                OrderHeader orderHeader = _db.OrderHeaders.First(o => o.OrderHeaderId == orderHeaderId);

                    var service = new SessionService();
                    Session session = service.Get(orderHeader.StripeSessionId);
                    
                    var paymentIntentService = new PaymentIntentService();
                    PaymentIntent paymentIntent = paymentIntentService.Get(session.PaymentIntentId);

                    if( paymentIntent.Status == "succeeded")
                    {
                        // then payment was successful
                        orderHeader.PaymentIntentId = paymentIntent.Id;
                        orderHeader.OrderStatus = SD.Status_Approved;
                       await  _db.SaveChangesAsync();

                       RewardDto rewardDto = new()
                       {
                           OrderId = orderHeader.OrderHeaderId,
                           RewardActivity = Convert.ToInt32(orderHeader.OrderTotal),
                           UserId = orderHeader.UserId!
                       };
                       // send reward message 
                       string topicName =  _configuration.GetValue<string>("TopicAndQueueNames:OrderCreatedTopic")!;
                       await _messageBus.PublishMessage(rewardDto,topicName);

                        _response.Result = _mapper.Map<OrderHeaderDto>(orderHeader);
                        
                    }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Result =  ex.Message;
            }
            return _response;
        }
   
        [Authorize]
        [HttpPost("UpdateOrderStatus/{orderId:int}")]
        public async Task<ResponseDto> UpdateOrderStatus(int orderId, [FromBody] string newStatus)
        {
            try
            {
                OrderHeader orderHeader = _db.OrderHeaders.First(u => u.OrderHeaderId == orderId);
                if(orderHeader != null)
                {
                    if(newStatus == SD.Status_Cancelled)
                    {
                        // We will give a refund
                        var options = new RefundCreateOptions
                        {
                            Reason = RefundReasons.RequestedByCustomer,
                            PaymentIntent = orderHeader.PaymentIntentId
                        };

                        var service = new RefundService();
                        Refund refund = service.Create(options);
                    }
                    orderHeader.OrderStatus = newStatus;
                    await _db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                
                _response.Result = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
    }
}
