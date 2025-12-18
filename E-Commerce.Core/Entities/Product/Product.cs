using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Entities.Product
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureURL { get; set;}

        public int ProductBrandId { get; set; }
        public ProductBrand Brand  { get; set;}
        public int ProductCategoryId { get; set; }
        public ProductCategory  Category { get; set; }
        

    }
}
