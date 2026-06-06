
using static Mango.Web.Utility.SD;

namespace Mango.Web.Models.Dto;

public class RequestDto
{
   public ApiTypeMethod ApiType { get; set; } = ApiTypeMethod.GET ;
   public string? Url { get; set; }
   public object? Data { get; set; }     
   public string? AccessToken { get; set; }

   public ContentType ContentType { get; set; } = ContentType.Json;
}

