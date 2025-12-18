using AdminDashboardMVC.Models;
using AutoMapper;
using E_Commerce.Core.Entities.Product;

namespace AdminDashboardMVC.Helpers
{
	public class MapProfiles:Profile
    {
        public MapProfiles()
        {
            CreateMap<Product,ProductViewModel>()
                .ForMember(d => d.ProductBrand, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.ProductCategory, o => o.MapFrom(s => s.Category.Name))
                ;
            CreateMap<ProductViewModel, Product>();

            CreateMap<BrandViewModel, ProductBrand>().ReverseMap();
        }
    }
}
