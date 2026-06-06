
using Mango.Web.Models.Dto;
using Mango.Web.Service.IService;
using Mango.Web.Utility;

namespace Mango.Web.Service;

public class CouponService(IBaseService baseService) : ICouponService
{
    private readonly IBaseService _baseService = baseService;

    public async Task<ResponseDto> CreateCouponAsync(CouponDto couponDto)
    {
        return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.POST,
            Data = couponDto,
            Url = SD.CouponAPIBase + "/api/couponapi" 
        });
    }

    public  async Task<ResponseDto> DeleteCouponAsync(int id)
    {
        return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.DELETE,
            Url = SD.CouponAPIBase + "/api/couponapi/" + id
        });
    }

    public async Task<ResponseDto> GetAllCouponsAsync()
    {
        return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.GET,
            Url = SD.CouponAPIBase + "/api/couponapi"
        });
    }

    public async Task<ResponseDto> GetCouponAsync(string couponCode)
    {
        return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.GET,
            Url = SD.CouponAPIBase + "/api/couponapi/getbycode" + couponCode
        });
    }

    public async Task<ResponseDto> GetCouponByIdAsync(int id)
    {
        return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.GET,
            Url = SD.CouponAPIBase + "/api/couponapi/" + id
        });
    }

    public async Task<ResponseDto> UpdateCouponAsync(CouponDto couponDto)
    {
       return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.PUT,
            Data = couponDto,
            Url = SD.CouponAPIBase + "/api/couponapi" 
        });
    }


}
