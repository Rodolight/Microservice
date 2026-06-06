using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Mango.Web.Models.Dto
{
    public class CouponDto
    {
        public int CouponId { get; set; }
        [DisplayName("Coupon Code")]
        public string CouponCode { get; set; }="";
         [DisplayName("Discount Amount")]
        public double DiscountAmount { get; set; }
         [DisplayName("Minimum Amount")]
        public int MinAmount { get; set; }
        
    }
    
}