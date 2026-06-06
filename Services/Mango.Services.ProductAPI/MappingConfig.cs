using AutoMapper;
using Mango.Services.ProductAPI;
using Mango.Services.ProductAPI.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Mango.Services.ProductPI
{
    public class MappingConfig
    {
      public static MapperConfiguration RegisterMaps() 
        {
            var mappingConfig =  new MapperConfiguration(config =>
            {
                config.CreateMap<ProductDto, Product>().ReverseMap();
            }, new NullLoggerFactory());
        
            return mappingConfig;
        }
    }
}
