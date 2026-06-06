using Mango.Web.Models;
using Mango.Web.Models.Dto;

namespace Mango.Web.Service.IService;

public interface ICartService
{
   Task<ResponseDto> GetCartByUsedrIdAsync(string userId);     
   Task<ResponseDto> UpsertCartAsync(CartDto cartDto);
   Task<ResponseDto> ApplyCartAsync(CartDto cartDto);
   Task<ResponseDto> RemoveFromCartAsync(int cartDetailsId);
   Task<ResponseDto> EmailCart(CartDto cartDto);
}
