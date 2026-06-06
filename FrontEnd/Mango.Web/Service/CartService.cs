
using Mango.Web.Models.Dto;
using Mango.Web.Service.IService;
using Mango.Web.Utility;

namespace Mango.Web.Service;

public class CartService(IBaseService baseService) : ICartService
{
    private readonly IBaseService _baseService = baseService;

    public async Task<ResponseDto> ApplyCartAsync(CartDto cartDto)
    {
        return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.POST,
            Data = cartDto,
            Url = SD.ShoppingCartAPIBase + "/api/cart/ApplyCoupon" 
        });
    }

    public async Task<ResponseDto> EmailCart(CartDto cartDto)
    {
          return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.POST,
            Data = cartDto,
            Url = SD.ShoppingCartAPIBase + "/api/cart/EmailCartRequest" 
        });
    }

    public async Task<ResponseDto> GetCartByUsedrIdAsync(string userId)
    {
         return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.GET,
            Url = SD.ShoppingCartAPIBase + "/api/cart/GetCart/"+ userId
        });
    }

    public async Task<ResponseDto> RemoveFromCartAsync(int cartDetailsId)
    {
        return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.POST,
            Data = cartDetailsId,
            Url = SD.ShoppingCartAPIBase + "/api/cart/RemoveCart" 
        });
    }

    public  async Task<ResponseDto> UpsertCartAsync(CartDto cartDto)
    {
        return await _baseService.SendAsync(new RequestDto()
        {
            ApiType =  SD.ApiTypeMethod.POST,
            Data = cartDto,
            Url = SD.ShoppingCartAPIBase + "/api/cart/CartUpsert" 
        });
    }
}
