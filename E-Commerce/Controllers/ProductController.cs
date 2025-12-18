using AutoMapper;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Core.Spcefication.EntityQueryPrams;
using E_Commerce.DTO;
using E_Commerce.Dtos;
using E_Commerce.Errors;
using E_Commerce.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{

    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService productService;
        private readonly IMapper mapper;

        public ProductController(IProductService productService
            ,IMapper mapper)
        {
            this.productService = productService;
            this.mapper = mapper;
        }
        [ProducesResponseType(typeof(IReadOnlyList<ProductToReturnDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpGet("All Products")]
        public async Task<ActionResult<IReadOnlyList<ProductToReturnDto>>> GetProducts([FromQuery]ProductQueryPrams queryPrams)
        {
            //var product = mapper.Map<ProductDto, Product>(productDto);
            var product = await productService.GetAllProductsAsync(queryPrams);     
            var productDto = mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(product);
            var datacount=await productService.GetCountAsync(queryPrams);
            return Ok(new Pagination<ProductToReturnDto>(queryPrams.PageSize,queryPrams.PageIndex,datacount, productDto));
        }

        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] ProductDto productDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(new APIResponse(400));
            }
            var product = mapper.Map<ProductDto, Product>(productDto);
            await productService.AddProductAsync(product);
            return Ok(productDto);
           // return CreatedAtAction(nameof(GetProductById), new {id = createdProduct.Id },createdProduct);
        }

        [ProducesResponseType(typeof(ProductToReturnDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse),StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductToReturnDto>> GetProductById(int id)
        {
            //var product = mapper.Map<ProductDto, Product>(productDto);
            var product= await productService.GetProductByIdAsync(id);
            if (product is null)
            {
                return NotFound(new APIResponse(404));
            }
            var productDto = mapper.Map<Product, ProductToReturnDto>(product);
            return Ok(productDto);
        }

        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id,ProductDto Dto)
        {
            //var product = mapper.Map<ProductDto, Product>(productDto);

            var product =await productService.GetProductByIdAsync(id);
            if (product is null)
            {
                return NotFound(new APIResponse(404));
            }
            product.Name = Dto.Name;
            product.Description = Dto.Description;
            product.Price = Dto.Price;
            product.PictureURL= Dto.PictureURL;
            product.ProductCategoryId = Dto.ProductCategoryId;
            product.ProductBrandId = Dto.ProductBrandId;
            await productService.UpdateProductAsync(product);
            return Ok(Dto);
        }
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveProduct(int id)
        {
            //var product = mapper.Map<ProductDto, Product>(productDto);

            var result =await productService.DeleteProductAsync(id);
            if (!result)
            {
                return NotFound(new APIResponse(404));
            }
            return Ok(new APIResponse(200));
        }

    }
}
