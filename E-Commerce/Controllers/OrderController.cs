using AutoMapper;
using E_Commerce.Core.Entities.Order_Aggregate;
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
    public class OrderController : ControllerBase
    {
        private readonly IOrderService orderService;
        private readonly IMapper mapper;

        public OrderController(IOrderService orderService,IMapper mapper)
        {
            this.orderService = orderService;
            this.mapper = mapper;
        }
        [ProducesResponseType(typeof(OrderToReturnDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse),StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto dto)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var Address=mapper.Map<AddressDto,Address>(dto.ShippingAddress);
            var order =await orderService.CreateOrderAsync(buyerEmail,dto.BasketId,dto.deliveryMethod,Address);
            if (order == null) {
                return BadRequest(new APIResponse(400));
            }
            var OrederToReturnDto = mapper.Map<Order, OrderToReturnDto>(order);
            return Ok(OrederToReturnDto);
        }

        [ProducesResponseType(typeof(IReadOnlyList<OrderToReturnDto>), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersToUser(string? sort)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            
            var order = await orderService.GetOrdersForUserAsync(buyerEmail,sort);
         
            var OrederToReturnDto = mapper.Map<IReadOnlyList<Order>,IReadOnlyList<OrderToReturnDto>>(order);
            return Ok(OrederToReturnDto);
        }

        [ProducesResponseType(typeof(IReadOnlyList<OrderToReturnDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status404NotFound)]
        [HttpGet("{orderId}")]
        public async Task<ActionResult<OrderToReturnDto>> GetOrder(int orderId)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);

            var order = await orderService.GetOrderByIdAsync(orderId,buyerEmail);
            if (order == null)
            {
                return NotFound(new APIResponse(404));
            }
            var OrederToReturnDto = mapper.Map<Order, OrderToReturnDto>(order);
            return Ok(OrederToReturnDto);
        }
    }
}
