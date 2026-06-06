using System.ComponentModel.DataAnnotations;

namespace Mango.Services.OrderAPI.Models;

public class OrderHeader
{
       [Key]
        public int OrderHeaderId  { get; set; }
        public string? UserId { get; set; }
        public string? CouponCode { get; set; }
        public double Discount { get; set; }
        public double OrderTotal { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime OrderTime { get; set; }
        public string? OrderStatus { get; set; } 
        public string? PaymentIntentId { get; set; } 
        public string? StripeSessionId { get; set; } 
        public IEnumerable<OrderDetails>? OrderDetails {get; set;}

}
