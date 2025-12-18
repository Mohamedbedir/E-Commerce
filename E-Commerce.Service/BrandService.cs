using E_Commerce.Core;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Core.Spcefication.BrandSpce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork unitOfWork;

        public BrandService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task AddBrandAsync(ProductBrand brand)
        {
            await unitOfWork.Repository<ProductBrand>().AddAsync(brand);
            await unitOfWork.CompleteAsync();
        }

        public async Task<bool> DeleteBrandAsync(int id)
        {
            var Brand =await unitOfWork.Repository<ProductBrand>().GetEntityByIdAsync(id);
            if (Brand is null)
            {
                return false;
            }
            unitOfWork.Repository<ProductBrand>().DeleteAsync(Brand);
            await unitOfWork.CompleteAsync();
            return true;
        }

        public Task<IReadOnlyList<ProductBrand>> GetAllBrandsAsync(string search, string sort)
        {
            var spec=new BrandLoadingSpce(search, sort);
            var Brands=unitOfWork.Repository<ProductBrand>().GetAllSpec(spec);
            return Brands;
        }

        public async Task<ProductBrand?> GetBrandByIdAsync(int id)
        {
            var spec = new BrandLoadingSpce(id);
            var brand = await unitOfWork.Repository<ProductBrand>().GetEntitySpec(spec);
            if (brand is null)
            {
                return null;
            }
            return brand;
        }

        public async Task UpdateBrandAsync(ProductBrand brand)
        {
            unitOfWork.Repository<ProductBrand>().UpdateAsync(brand);
            await unitOfWork.CompleteAsync();
        }
    }
}
