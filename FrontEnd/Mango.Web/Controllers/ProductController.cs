using System.Runtime.CompilerServices;
using Mango.Web.Models;
using Mango.Web.Models.Dto;
using Mango.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mango.Web.Controllers
{

    public class ProductController(IProductService productService) : Controller
    {
        private readonly IProductService _productService = productService;

        // GET: ProductController
        public async Task<IActionResult> ProductIndex()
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
        
        
        public IActionResult Test()
        {

            return View();
        }
        public IActionResult ProductCreate()
        {

            return View();
        }
        
          [HttpPost]
          public async Task<IActionResult> ProductCreate(ProductDto Product)
        {
            if (ModelState.IsValid)
            {
                ResponseDto response = await _productService.CreateProductAsync(Product);
                if (response != null && response.IsSuccess)
                {
                    TempData["success"] = "Product created successfully!";
                    return RedirectToAction(nameof(ProductIndex));
                }
                else
                {
                    TempData["error"] =  response?.Message;
                }

            }
            
            return View();
        }
   
     
        public async Task<IActionResult> ProductEdit(int productId)
        {
             ResponseDto response = await _productService.GetProductByIdAsync(productId);

              if(response != null && response.IsSuccess ){
                // ?? "" Added to resolve possible null reference warning
                ProductDto? model =  JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(response.Result)??"");
                return View(model);
            }else
            {
                TempData["error"] =  response?.Message;
            }

            return NotFound();
        }

                  [HttpPost]
        public async Task<IActionResult> ProductEdit(ProductDto Product)
        {
            if (ModelState.IsValid)
            {
                ResponseDto response = await _productService.UpdateProductAsync(Product);
                if (response != null && response.IsSuccess)
                {
                    TempData["success"] = "Product updated successfully!";
                    return RedirectToAction(nameof(ProductIndex));
                }
                else
                {
                    TempData["error"] =  response?.Message;
                }
            }

            
            return View();
        }

         
        public async Task<IActionResult> ProductDelete(int productId)
        {
             ResponseDto response = await _productService.GetProductByIdAsync(productId);

              if(response != null && response.IsSuccess ){
                // ?? "" Added to resolve possible null reference warning
                ProductDto? model =  JsonConvert.DeserializeObject<ProductDto>(Convert.ToString(response.Result)??"");
                //ViewBag.ShowModal = model;
                //ViewBag.Model = model;
                 //return RedirectToAction(nameof(_DeleteProduct));
                return View(model);
                //  return RedirectToAction(nameof(ProductIndex));
                //return Ok(model);
            }else
            {
                TempData["error"] =  response?.Message;
            }

            return NotFound();
        }

     
        [HttpPost]
       public async Task<IActionResult> ProductDelete(ProductDto productDto)
        {
             ResponseDto response = await _productService.DeleteProductAsync(productDto.ProductId);

             if(response != null && response.IsSuccess ){
              TempData["success"] = "Product deleted successfully!";
              return RedirectToAction(nameof(ProductIndex));
             }else
            {
                TempData["error"] =  response?.Message;
            }
            return View(productDto);
        }
    }
}
