using E_Commerce.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Spcefication.ProductSpce
{
    public class ProductSpecMVc : BaseSpecification<Product>
    {
        public ProductSpecMVc()
        {
            Includes.Add(p => p.Brand);
            Includes.Add(p => p.Category);

        }
        public ProductSpecMVc(string? name) : base(p => p.Name == name)
        {
            Includes.Add(p => p.Brand);
            Includes.Add(p => p.Category);
        }
    }
}