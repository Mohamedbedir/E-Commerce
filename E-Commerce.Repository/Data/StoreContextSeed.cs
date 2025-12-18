using E_Commerce.Core.Entities.Order_Aggregate;
using E_Commerce.Core.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Repository.Data
{
    public static class StoreContextSeed
    {
        public async static Task SeedAsync(StoreDbContext context)
        {

            if (context.Products.Count() > 0)
            {
                var PathProductData = File.ReadAllText("../E-Commerce.Repository/Data/DataSeed/products.json");
                var ProductData = JsonSerializer.Deserialize<List<Product>>(PathProductData);

                if (ProductData?.Count() == 0)
                {
                    //ProductData = ProductData.Select(p => new Product()
                    //{
                    //    Name = p.Name,
                    //    Description=p.Description,
                    //    Price=p.Price,
                    //    PictureURL=p.PictureURL,
                    //    ProductBrandId=p.ProductBrandId,
                    //    ProductCategoryId=p.CategoryId

                    //}).ToList();

                    foreach (var item in ProductData)
                    {
                        context.Set<Product>().Add(item);
                    }
                    await context.SaveChangesAsync();
                }
            }



            if (context.Brands.Count() == 0)
            {
                var PathBrandData = File.ReadAllText("../E-Commerce.Repository/Data/DataSeed/brands.json");

                var BrandData = JsonSerializer.Deserialize<List<ProductBrand>>(PathBrandData);

                if (BrandData is not null && BrandData.Count() > 0)
                {


                    foreach (var item in BrandData)
                    {
                        context.Set<ProductBrand>().Add(item);
                    }
                    await context.SaveChangesAsync();
                }
            }


            if (context.Categories.Count() == 0)
            {
                var PathCategoryData = File.ReadAllText("../E-Commerce.Repository/Data/DataSeed/categories.json");
                var CategoryData = JsonSerializer.Deserialize<List<ProductCategory>>(PathCategoryData);

                if (CategoryData is not null && CategoryData.Count() > 0)
                {
                    CategoryData = CategoryData.Select(c => new ProductCategory()
                    {
                        Name = c.Name,
                    }).ToList();

                    foreach (var item in CategoryData)
                    {
                        context.Set<ProductCategory>().Add(item);
                    }
                    await context.SaveChangesAsync();
                }
            }


            if (context.DeliveryMethods.Count() == 0)
            {
                var DeliveryPathData = File.ReadAllText("../E-Commerce.Repository/Data/DataSeed/delivery.json");
                var DeliveryMethodsData = JsonSerializer.Deserialize<List<DeliveryMethod>>(DeliveryPathData);

                if (DeliveryMethodsData is not null && DeliveryMethodsData.Count() > 0)
                {


                    foreach (var item in DeliveryMethodsData)
                    {
                        context.Set<DeliveryMethod>().Add(item);
                    }
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
