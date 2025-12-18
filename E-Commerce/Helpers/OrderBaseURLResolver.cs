using AutoMapper;
using E_Commerce.Core.Entities.Order_Aggregate;
using E_Commerce.Dtos;

namespace E_Commerce.Helpers
{
    public class OrderBaseURLResolver : IValueResolver<OrderItem, OrderItemDto, string>
    {
        private readonly IConfiguration configuration;

        public OrderBaseURLResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.Product.PictureUrl))
            {
                return $"{configuration["APIBaseURL"]}/{source.Product.PictureUrl}";
                
            }
            return string.Empty;
        }
    }
}
