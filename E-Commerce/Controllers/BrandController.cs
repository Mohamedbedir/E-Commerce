using AutoMapper;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.DTO;
using E_Commerce.Dtos;
using E_Commerce.Errors;
using E_Commerce.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService brandService;
        private readonly IMapper mapper;

        public BrandController(IBrandService brandService,IMapper mapper)
        {
            this.brandService = brandService;
            this.mapper = mapper;
        }
        [ProducesResponseType(typeof(IReadOnlyList<BrandToReturnDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<BrandToReturnDto>>> GetAllBrands(string? search ,string? sort)
        {
            var brands=await brandService.GetAllBrandsAsync(search, sort);
            var BrandsMapped=mapper.Map<IReadOnlyList<ProductBrand>,IReadOnlyList<BrandToReturnDto>>(brands);
            return Ok(BrandsMapped);
        }


        [ProducesResponseType(typeof(BrandToReturnProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<BrandToReturnProductDto>> GetBrandById(int id)
        {
            var brand = await brandService.GetBrandByIdAsync(id);
            if (brand == null)
            {
                return NotFound(new APIResponse(404));
            }
            var brandMapped = mapper.Map<ProductBrand, BrandToReturnProductDto>(brand);
            return Ok(brandMapped);
        }


        [ProducesResponseType(typeof(BrandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> CreateBrand([FromBody]BrandDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new APIResponse(400));
            }
            var brand =mapper.Map<BrandDto, ProductBrand>(dto);
            await brandService.AddBrandAsync(brand);
            return Ok(dto);
        }

        [ProducesResponseType(typeof(BrandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBrand(int id, BrandDto Dto)
        {
            //var product = mapper.Map<ProductDto, Product>(productDto);

            var brand = await brandService.GetBrandByIdAsync(id);
            if (brand is null)
            {
                return NotFound(new APIResponse(404));
            }
            brand.Name = Dto.Name;
            await brandService.UpdateBrandAsync(brand);
            return Ok(Dto);
        }

        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveBrand(int id) { 
           var res=await brandService.DeleteBrandAsync(id);
            if (!res)
            {
                return NotFound(new APIResponse(404));
            }
            return Ok(new APIResponse(200));
        }
    }
}
