using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using Mango.Web.Utility;

namespace Mango.Web.Models.Dto;

public class ProductDto
{
 
   public int ProductId { get; set; }
   public string Name { get; set; } = "";
   public double Price { get; set; }
   public string Description { get; set; } = "";
   [DisplayName("Category Name")]
   public string CategoryName { get; set; } = "";
   [DisplayName("Image Url")]
   public string? ImageUrl { get; set; } = "";
   public string? ImageLocalPath { get; set; } = "";
   
   [Range(1,100)]
   public int Count { get; set; } = 1;
   [MaxFileSize(1)]
   [AllowedExtensions([".jpg", ".png"])]
   public IFormFile? Image {get; set;}
    
}
