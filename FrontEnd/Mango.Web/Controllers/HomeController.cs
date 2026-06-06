using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mango.Web.Models;
using Mango.Web.Models.Dto;
using Mango.Web.Service.IService;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization;
using Duende.IdentityModel;

namespace Mango.Web.Controllers;

public class HomeController(IProductService productService, ICartService cartService) : Controller
{
    private readonly IProductService _productService = productService;

    private readonly ICartService _cartService = cartService;

    public async Task<IActionResult> Index()
    {
        List<ProductDto>? list = [];
            ResponseDto response = await _productService.GetAllProductsAsync();
            if(response != null && response.IsSuccess ){
                // ?? "" Added to resolve possible null reference warning
                list =  JsonConvert.DeserializeObject<List<ProductDto>>(Convert.ToString(response.Result)??"");
            }else
            {
                TempData["error"] =  response?.Message;
            }

            return View(list);
    }

     [Authorize]
     public async Task<IActionResult> ProductDetails(int productId)
    {
        ProductDto? model = new ();
            ResponseDto response = await _productService.GetProductByIdAsync(productId);
            if(response != null && response.IsSuccess ){
                // ?? "" Added to resolve possible null reference warning
                model =  JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(response.Result)??"");
            }else
            {
                TempData["error"] =  response?.Message;
            }

            return View(model);
    }


     [Authorize]
     [HttpPost]
     [ActionName("ProductDetails")]
     public async Task<IActionResult> ProductDetails(ProductDto productDto)
    {
        CartDto cartDto = new()
        {
            CartHeader = new CartHeaderDto
            {
                UserId = User.Claims.Where(u => u.Type == JwtClaimTypes.Subject)?.FirstOrDefault()?.Value
            }

        };

        CartDetailsDto cartDetails = new()
        {
            Count = productDto.Count,
            ProductId =  productDto.ProductId
        };
        List<CartDetailsDto> cartDetailsDtos = [cartDetails];
        cartDto.CartDetails = cartDetailsDtos;

            ResponseDto response = await _cartService.UpsertCartAsync(cartDto);
            if(response != null && response.IsSuccess ){
              TempData["success"] =  "Item has been added to the Shopping Cart";
              return RedirectToAction(nameof(Index));

            }else
            {
                TempData["error"] =  response?.Message;
            }

            return View(productDto);
    }


    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
