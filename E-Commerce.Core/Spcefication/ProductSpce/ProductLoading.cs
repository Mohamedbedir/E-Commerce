using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Spcefication.EntityQueryPrams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication.ProductSpce
{
    public class ProductLoading:BaseSpecification<Product>
    {

        public ProductLoading(ProductQueryPrams queryPrams):base(
            p=>
            (string.IsNullOrEmpty(queryPrams.Search) || p.Name.ToLower().Contains(queryPrams.Search))&&
            (!queryPrams.BrandId.HasValue || p.ProductBrandId==queryPrams.BrandId.Value)&&
            (!queryPrams.CategoryId.HasValue || p.ProductCategoryId==queryPrams.CategoryId.Value)

            // True || ....             False || (F or T)
            // True && (F or T)             False && (F or T)
            )
        {
            Includes.Add(p => p.Brand);
            Includes.Add(p=>p.Category);

            if (!string.IsNullOrEmpty(queryPrams.Sort))
            {
                switch (queryPrams.Sort)
                {
                    case "PriceAsc":
                        AddOrderBy(p => p.Price);
                        break;
                    case "PriceDsc":
                        AddOrderByDesc(p => p.Price);
                        break;
                    case "NameDsc":
                        AddOrderByDesc(p => p.Name);
                        break;
                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }

            }
            else
            {
                AddOrderBy(p => p.Id);
            }

            //pagination


            // Total product =      18
            // page size=5
            // index= 2
            //skip= (2-1 )* pagesize

            ApplyPagination((queryPrams.PageIndex - 1) * queryPrams.PageSize, queryPrams.PageSize);
        
        }
        public ProductLoading(int id):base(p=>p.Id==id)
        {
            Includes.Add(p=> p.Brand);
            Includes.Add(p=> p.Category);
        }
    }
}
