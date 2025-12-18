using AutoMapper;
using E_Commerce.Core.Entities.Product;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Dtos;
using E_Commerce.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WishListController : ControllerBase
    {
        private readonly IWishListService wishListService;
        private readonly IMapper mapper;

        public WishListController(IWishListService wishListService,IMapper mapper)
        {
            this.wishListService = wishListService;
            this.mapper = mapper;
        }

        [ProducesResponseType(typeof(WishList), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpGet()]
        public async Task<IActionResult> GetWishListByEmail()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var wish=await wishListService.GetWishListByEmailAsync(email);
            if (wish == null)
            {
                return NotFound(new APIResponse(404));
            }

            return Ok(new
            {
                id = wish.Id,
                Email = wish.Email,
                CreatedAt = wish.CreatedAt,
                Products = wish.products.Select(P => new
                {
                    id = P.Id,
                    Name = P.Name,
                    Description = P.Description,
                    PictureURL = P.PictureURL,
                    Price = P.Price,
                })
            });
        
        }
        [ProducesResponseType(typeof(WishList), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        [HttpPost] 
        public async Task<IActionResult> CreateWishList(WishListDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(new APIResponse(400));
            }

            var Dtomaped = mapper.Map<WishListDto, WishList>(dto);
            await wishListService.AddWishListService(Dtomaped);
            return Ok(Dtomaped);
        }

        [HttpPost("{wishId}/add-product/{productId}")]
        public async Task<IActionResult> AddProductToWishList(int wishId,int productId)
        {
            try
            {
                await wishListService.AddProductToWishListService(wishId, productId);
                return Ok("Product Added To WishList");

            }
            catch(Exception ex)
            {
                return BadRequest(new APIResponse(400, ex.Message));    
            }
        }

        [HttpDelete("{wishId}/remove-product/{productId}")]
        public async Task<IActionResult> RemoveProductToWishList(int wishId, int productId)
        {
            try
            {
                await wishListService.RemoveProductToWishListService(wishId, productId);
                return Ok("Product Removed From WishList");

            }
            catch (Exception ex)
            {
                return BadRequest(new APIResponse(400, ex.Message));
            }
        }
    }
}
