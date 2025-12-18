using E_Commerce.Core;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Core.Spcefication.CategorySpce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task AddCategory(ProductCategory category)
        {
            await unitOfWork.Repository<ProductCategory>().AddAsync(category);
            await unitOfWork.CompleteAsync();
        }

        public async Task<bool> DeleteCategory(int id)
        {
            var category = await unitOfWork.Repository<ProductCategory>().GetEntityByIdAsync(id);
            if (category == null)
            {
                return false;
            }
            unitOfWork.Repository<ProductCategory>().DeleteAsync(category);
            await unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IReadOnlyList<ProductCategory>> GetAllCategories(string? search, string? sort)
        {
            var spec=new CategoryLoadingSpc(search, sort);
            var Categories =await unitOfWork.Repository<ProductCategory>().GetAllSpec(spec);
            return Categories;
        }

        public async Task<ProductCategory?> GetCategoryById(int id)
        {
            var spec = new CategoryLoadingSpc(id);
            var category=await unitOfWork.Repository<ProductCategory>().GetEntitySpec(spec);
            if(category == null)
            {
                return null;
            }
            return category;
        }

        public async Task UpdateCategory(ProductCategory category)
        {
            unitOfWork.Repository<ProductCategory>().UpdateAsync(category);
            await unitOfWork.CompleteAsync();
        }
    }
}
