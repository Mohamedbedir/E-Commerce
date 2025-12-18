using AutoMapper;
using E_Commerce.Core.Entities.Cart;
using E_Commerce.Core.Repository.Contracts;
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
    public class CartController : ControllerBase
    {
        private readonly ICartRepository cartRepository;
        private readonly IMapper mapper;

        public CartController(ICartRepository cartRepository,IMapper mapper)
        {
            this.cartRepository = cartRepository;
            this.mapper = mapper;
        }

        [ProducesResponseType(typeof(CustomerCart), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(CustomerCart), StatusCodes.Status200OK)]
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerCart>> GetCart(string id) 
        {
            var cart=await cartRepository.GetCartByIdAsync(id);
            return Ok(cart?? new CustomerCart(id));
        }

        [ProducesResponseType(typeof(CustomerCart), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<CustomerCart>> UpdateCart(CustomerCartDto cart) 
        {
            var customercartMapped = mapper.Map<CustomerCartDto, CustomerCart>(cart);
            var CreatedOrUpdatedCart = await cartRepository.UpdateCartAsync(customercartMapped);
            if(CreatedOrUpdatedCart == null) 
            {
                return BadRequest(new APIResponse(400));
            }
            return Ok(CreatedOrUpdatedCart);
        }


        [HttpDelete("{id}")]
        public async Task DeleteCart(string id)
        {
            await cartRepository.DeleteCartAsync(id);
        }
    }
}
