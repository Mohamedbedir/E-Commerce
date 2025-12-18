using AutoMapper;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Dtos;
using E_Commerce.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;
        private readonly IMapper mapper;

        public CategoryController(ICategoryService categoryService,IMapper mapper)
        {
            this.categoryService = categoryService;
            this.mapper = mapper;
        }

        [ProducesResponseType(typeof(IReadOnlyList<CategoryToReturnDto>), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<CategoryToReturnDto>>> GetCategories(string? search, string? sort)
        {
            var categories=await categoryService.GetAllCategories(search, sort);
            var categoryMapped=mapper.Map<IReadOnlyList<ProductCategory>,IReadOnlyList<CategoryToReturnDto>>(categories);
            return Ok(categoryMapped);
        }

        [ProducesResponseType(typeof(CategoryToReturnProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category=await categoryService.GetCategoryById(id);
            if (category == null)
            {
                return NotFound(new APIResponse(404));
            }
            var Category = mapper.Map<ProductCategory, CategoryToReturnProductDto>(category);
            // return Ok(Category);
            return Ok(new
            {
                id = Category.Id,
                Name = Category.Name,
                Producrs = Category.Products.Select(P => new
                {
                    id = P.Id,
                    Name = P.Name,
                    Description = P.Description,
                    PictureURL = P.PictureURL,
                    Price = P.Price,
                   // BrandId = P.ProductBrandId,
                    Brand = P.Brand,
                    //CategoryId = P.ProductCategoryId,
                    Category = P.Category
                })
            });
        }


        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse),StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody]CategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new APIResponse(400));
            }
            var category = mapper.Map<CategoryDto, ProductCategory>(dto);
            await categoryService.AddCategory(category);
            return Ok(dto);
        }

        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, CategoryDto dto)
        {
            var category=await categoryService.GetCategoryById(id);
            if (category is null)
            {
                return NotFound(new APIResponse(404));
            }
            category.Name=dto.Name;
            await categoryService.UpdateCategory(category);
            return Ok(dto);
        }

        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await categoryService.DeleteCategory(id);
            if (!category)
            {
                return NotFound(new APIResponse(404));
            }
           
            return Ok(new APIResponse(200));
        }



    }
}
