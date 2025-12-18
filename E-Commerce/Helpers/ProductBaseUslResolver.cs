using AutoMapper;
using AutoMapper.Execution;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Dtos;

namespace E_Commerce.Helpers
{
    public class ProductBaseUslResolver : IValueResolver<Product, ProductToReturnDto, string>
    {
        private readonly IConfiguration configuration;

        public ProductBaseUslResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Resolve(Product source, ProductToReturnDto destination, string destMember, ResolutionContext context)
        {
            if(!string.IsNullOrEmpty(source.PictureURL))
            {
                return $"{configuration["APIBaseURL"]}/{source.PictureURL}";
            }
            return string.Empty ;
        }
    }
}
