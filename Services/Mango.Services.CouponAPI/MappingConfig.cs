using AutoMapper;
using Mango.Services.CouponAPI.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace Mango.Services.CouponAPI;

public class MappingConfig
{
  public static MapperConfiguration RegisterMaps() 
    {
        var mappingConfig =  new MapperConfiguration(config =>
        {
            config.CreateMap<CouponDto, Coupon>();
            config.CreateMap<Coupon, CouponDto>();
        }, new NullLoggerFactory());
        
        return mappingConfig;
    }
}
