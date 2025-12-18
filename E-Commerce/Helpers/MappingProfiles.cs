using AutoMapper;
using E_Commerce.Core.Entities.Cart;
using E_Commerce.Core.Entities.Order_Aggregate;
using E_Commerce.Core.Entities.Product;
using E_Commerce.DTO;
using E_Commerce.Dtos;

namespace E_Commerce.Helpers
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
        {
            CreateMap<ProductDto, Product>();
              //   .ForMember(d => d.Brand,
              // opt => opt.MapFrom(src => new ProductBrand { Id = src.ProductBrandId, Name = src.Brand }))
              //.ForMember(dest => dest.Category,
              // opt => opt.MapFrom(src => new ProductCategory { Id = src.ProductCategoryId, Name = src.Category }));

                //.ForMember(d => d.Category, o => new ProductCategory { products=o.})
                //.ForMember(d => d.Brand, o => o.MapFrom(s => s.Brand))
                //;
            CreateMap<Product, ProductToReturnDto>()
                .ForMember(d=>d.Brand,o=>o.MapFrom(s=>s.Brand.Name))
                .ForMember(d => d.Category, o => o.MapFrom(s => s.Category.Name))
                .ForMember(d => d.PictureURL, o => o.MapFrom<ProductBaseUslResolver>());


            CreateMap<BrandDto, ProductBrand>();
            CreateMap<ProductBrand,BrandToReturnDto>();
            CreateMap<ProductBrand,BrandToReturnProductDto>();

            CreateMap<CategoryDto, ProductCategory>();
            CreateMap<ProductCategory, CategoryToReturnDto>();
            CreateMap<ProductCategory, CategoryToReturnProductDto>()
                .ForMember(d=>d.Products,o=>o.MapFrom(s=>s.products));

            CreateMap<WishListDto, WishList>();

            CreateMap<CustomerCartDto, CustomerCart>();
            CreateMap<CartItemDto,CartItem>();

            CreateMap<AddressDto, Address>()
                .ForMember(d => d.FirstName, o => o.MapFrom(s => s.FName))
                .ForMember(d => d.LastName, o => o.MapFrom(s => s.LName));
            CreateMap<Order, OrderToReturnDto>()
                .ForMember(d => d.OrderId, o => o.MapFrom(s => s.Id))
                .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName))
                .ForMember(d=>d.DeliveryMethodCost,o=>o.MapFrom(s=>s.DeliveryMethod.Cost));
            CreateMap<OrderItem, OrderItemDto>()
               .ForMember(d => d.ProductId, o => o.MapFrom(s => s.Product.ProductId))
               .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.ProductName))
               .ForMember(d => d.PictureURL, o => o.MapFrom(s => s.Product.PictureUrl))
               .ForMember(d=>d.PictureURL,o=>o.MapFrom<OrderBaseURLResolver>());

            CreateMap<DeliveryMethodDto, DeliveryMethod>();
        }
    }
}
