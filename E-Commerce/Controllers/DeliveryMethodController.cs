using AutoMapper;
using E_Commerce.Core.Entities.Order_Aggregate;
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
    public class DeliveryMethodController : ControllerBase
    {
        private readonly IDeliveryMethodService deliveryMethodservice;
        private readonly IMapper mapper;

        public DeliveryMethodController(IDeliveryMethodService deliveryMethodservice
            ,IMapper mapper)
        {
            this.deliveryMethodservice = deliveryMethodservice;
            this.mapper = mapper;
        }

        [ProducesResponseType(typeof(IReadOnlyList<DeliveryMethod>), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetAllMethods(string? search,string? sort) 
        {
            var Methods=await deliveryMethodservice.GetAllDeliveryMethodsService(search, sort);
            return Ok(Methods);
        
        }
        [ProducesResponseType(typeof(DeliveryMethod), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse),StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<DeliveryMethod>> GetDeliveryMethodById(int id)
        {
            var Method = await deliveryMethodservice.GetDeliveryMethodService(id);
            if (Method == null)
            {
                return NotFound(new APIResponse(404));
            }
            return Ok(Method);

        }
        [ProducesResponseType(typeof(DeliveryMethodDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        [HttpPost()]
        public async Task<ActionResult<DeliveryMethod>> AddMethod(DeliveryMethodDto method)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new APIResponse(400));
            }
            var methodmaped=mapper.Map<DeliveryMethodDto,DeliveryMethod>(method);
            await deliveryMethodservice.CreateDeliveryMethodService(methodmaped);         
            return Ok(method);

        }
        [ProducesResponseType(typeof(DeliveryMethodDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        [HttpPut("{id}")]
        public async Task<ActionResult<DeliveryMethod>> UpdateMethod(int id,DeliveryMethodDto dto)
        {
            var method =await deliveryMethodservice.GetDeliveryMethodService(id);
            if (method == null)
                return NotFound(new APIResponse(404));
            method.ShortName = dto.ShortName;
            method.Description = dto.Description;
            method.Cost=dto.Cost;
            method.DeliveryTime = dto.DeliveryTime;
            await deliveryMethodservice.UpdateDeliveryMethodService(method);
            return Ok(method);
        }
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMethod(int id)
        {
            var method = await deliveryMethodservice.DeleteDeliveryMethodService(id);
            if (!method)
                return NotFound(new APIResponse(404));
      
            return Ok(new APIResponse(200));
        }
    }
}
