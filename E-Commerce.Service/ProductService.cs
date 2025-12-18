using E_Commerce.Core;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Core.Spcefication.EntityQueryPrams;
using E_Commerce.Core.Spcefication.ProductSpce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service
{
    public class ProductService :IProductService
    {
        private readonly IUnitOfWork unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

       

       

        public async Task<IReadOnlyList<Product>> GetAllProductsAsync(ProductQueryPrams queryPrams)
        {
            var spec = new ProductLoading(queryPrams);
            var products= await unitOfWork.Repository<Product>().GetAllSpec(spec);
            return products;
        }

        public async Task<int> GetCountAsync(ProductQueryPrams queryPrams)
        {
            var spec=new ProductLoading(queryPrams);
            return await unitOfWork.Repository<Product>().GetCountAsync(spec);
        }

        public Task<Product> GetProductByIdAsync(int id)
        {
            var spec = new ProductLoading(id);
           var product= unitOfWork.Repository<Product>().GetEntitySpec(spec);
           return product;
        }

        public async Task AddProductAsync(Product product)
        {
            await unitOfWork.Repository<Product>().AddAsync(product);
            await unitOfWork.CompleteAsync();
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            var product=await unitOfWork.Repository<Product>().GetEntityByIdAsync(id);
            if (product is null)
            {
                return false;
            }
            unitOfWork.Repository<Product>().DeleteAsync(product);
            await unitOfWork.CompleteAsync();
            return true;
        }
        public async Task UpdateProductAsync(Product product)
        {
            unitOfWork.Repository<Product>().UpdateAsync(product);
            await unitOfWork.CompleteAsync();
        }

        
    }
}
