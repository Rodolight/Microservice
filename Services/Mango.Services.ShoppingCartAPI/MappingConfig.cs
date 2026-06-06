using AutoMapper;
using Mango.Services.ShoppingCartAPI.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Mango.Services.ShoppingCartAPI;

public class MappingConfig
{
      public static MapperConfiguration RegisterMaps() 
        {
            var mappingConfig =  new MapperConfiguration(config =>
            {
                config.CreateMap<CartHeader, CartHeaderDto>().ReverseMap();
                 config.CreateMap<CartDetails, CartDetailsDto>().ReverseMap();
            }, new NullLoggerFactory());
        
            return mappingConfig;
        }
}
