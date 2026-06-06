using System.Runtime.CompilerServices;
using Mango.Web.Models;
using Mango.Web.Models.Dto;
using Mango.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mango.Web.Controllers
{

    public class CouponController(ICouponService couponService) : Controller
    {
        private readonly ICouponService _couponService = couponService;

        // GET: CouponController
        public async Task<IActionResult> CouponIndex()
        {
            List<CouponDto>? list = [];
            ResponseDto response = await _couponService.GetAllCouponsAsync();
            if(response != null && response.IsSuccess ){
                // ?? "" Added to resolve possible null reference warning
                list =  JsonConvert.DeserializeObject<List<CouponDto>>(Convert.ToString(response.Result)??"");
            }else
            {
                TempData["error"] =  response?.Message;
            }

            return View(list);
        }
        
        
        public IActionResult Test()
        {

            return View();
        }
        public IActionResult CouponCreate()
        {

            return View();
        }
        
          [HttpPost]
          public async Task<IActionResult> CouponCreate(CouponDto coupon)
        {
            if (ModelState.IsValid)
            {
                ResponseDto response = await _couponService.CreateCouponAsync(coupon);
                if (response != null && response.IsSuccess)
                {
                    TempData["success"] = "Coupon created successfully!";
                    return RedirectToAction(nameof(CouponIndex));
                }
                else
                {
                    TempData["error"] =  response?.Message;
                }

            }
            
            return View();
        }
   
         
        public async Task<IActionResult> CouponDelete(int couponId)
        {
             ResponseDto response = await _couponService.GetCouponByIdAsync(couponId);

              if(response != null && response.IsSuccess ){
                // ?? "" Added to resolve possible null reference warning
                CouponDto? model =  JsonConvert.DeserializeObject<CouponDto>(Convert.ToString(response.Result)??"");
                //ViewBag.ShowModal = model;
                //ViewBag.Model = model;
                 //return RedirectToAction(nameof(_DeleteCoupon));
                return View(model);
                //  return RedirectToAction(nameof(CouponIndex));
                //return Ok(model);
            }else
            {
                TempData["error"] =  response?.Message;
            }



            return NotFound();
        }

     
        [HttpPost]
       public async Task<IActionResult> CouponDelete(CouponDto couponDto)
        {
             ResponseDto response = await _couponService.DeleteCouponAsync(couponDto.CouponId);

             if(response != null && response.IsSuccess ){
              TempData["success"] = "Coupon deleted successfully!";
              return RedirectToAction(nameof(CouponIndex));
             }else
            {
                TempData["error"] =  response?.Message;
            }
            return View(couponDto);
        }
    }
}
