
using AutoMapper;
using Mango.Services.CouponAPI.Data;
using Mango.Services.CouponAPI.Models;
using Mango.Services.CouponAPI.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Mango.Services.CouponAPI.Controllers
{
    [Route("api/couponapi")]
    [ApiController]
    [Authorize]
    public class CouponAPIController : ControllerBase
    {
        private readonly AppDbContext _db;
        private ResponseDto _response;
        private IMapper _mapper;

        public CouponAPIController(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
            _response = new ResponseDto();
        }

        [HttpGet]
        public ResponseDto Get()
        {
            try
            {
                IEnumerable<Coupon> objectList = [.. _db.Coupon];
                _response.Result = _mapper.Map<IEnumerable<CouponDto>>(objectList);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            
            }
            return _response;
           
        }

         [HttpGet]
         [Route("{id:int}")]
        public ResponseDto Get(int id)
        {
            try
            {
                Coupon obj = _db.Coupon.First(r => r.CouponId==id);
                _response!.Result = _mapper.Map<CouponDto>(obj);

            }
            catch (Exception ex)
            {
                 _response!.IsSuccess = false;
                _response.Message = ex.Message;
               // _response = null;
            }
            return _response!;
          
        }

         [HttpGet]
         [Route("GetByCode/{code}")]
        public ResponseDto GetByCode(string code)
        {
            try
            {
                Coupon obj = _db.Coupon.First(c => c.CouponCode!.ToLower() == code.ToLower());
                _response!.Result = _mapper.Map<CouponDto>(obj);

            }
            catch (Exception ex)
            {
                 _response!.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response!;
          
        }
        
        [HttpPost]
        [Authorize(Roles ="ADMIN")]
        public ResponseDto Post([FromBody] CouponDto couponDto)
        {
            try
            {
                Coupon obj = _mapper.Map<Coupon>(couponDto);
                _db.Coupon.Add(obj);
                _db.SaveChanges();

// create coupon in Stripe
                var options = new Stripe.CouponCreateOptions
                {
                    Duration = "once",
                    Id = couponDto.CouponCode,
                    AmountOff = (long)(couponDto.DiscountAmount * 100),
                    Name = couponDto.CouponCode,
                    Currency = "usd"
                };

                var service = new Stripe.CouponService();
                Stripe.Coupon coupon = service.Create(options);
// end coupon in Stripe

                _response!.Result = _mapper.Map<CouponDto>(obj);

            }
            catch (Exception ex)
            {
                 _response!.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response!;
          
        }

          [HttpPut]
          [Authorize(Roles ="ADMIN")]
        public ResponseDto Put([FromBody] CouponDto couponDto)
        {
            try
            {
                Coupon obj = _mapper.Map<Coupon>(couponDto);
                _db.Coupon.Update(obj);
                _db.SaveChanges();

                _response!.Result = _mapper.Map<CouponDto>(obj);

            }
            catch (Exception ex)
            {
                 _response!.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response!;
          
        }
        
        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles ="ADMIN")]
        public ResponseDto Delete(int id)
        {
            try
            {
                Coupon obj = _db.Coupon.First(d => d.CouponId == id);
                _db.Coupon.Remove(obj);
                _db.SaveChanges();

// Delete coupon from Stripe
                var service = new Stripe.CouponService();
                service.Delete(obj.CouponCode);
// end Delete coupon from Stripe

                _response!.Result = _mapper.Map<CouponDto>(obj);

            }
            catch (Exception ex)
            {
                 _response!.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response!;
          
        }

    }
}
