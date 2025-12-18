using E_Commerce.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication.BrandSpce
{
    public class BrandLoadingSpce:BaseSpecification<ProductBrand>
    {
        public BrandLoadingSpce(int id):base(b=>b.Id==id)
        {
            Includes.Add(b=>b.products);
        }

        public BrandLoadingSpce(string? search,string? sort):base(
             b=> (string.IsNullOrEmpty(search) || b.Name.ToLower().Contains(search))
            // True || ....             False || (F or T)
            )
        {
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "NameAsc":
                        AddOrderBy(b=>b.Name);
                        break;
                    case "NameDsc":
                        AddOrderByDesc(b=>b.Name);
                        break;
                    default:
                        AddOrderByDesc(b=>b.Id);
                        break;
                }
            }
            else
            {
                AddOrderBy(b => b.Id);
            }
        }
    }
}
