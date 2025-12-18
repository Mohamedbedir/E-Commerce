using AutoMapper;
using E_Commerce.Core.Entities.Identity;
using E_Commerce.Core.Service.Contracts;
using E_Commerce.Dtos;
using E_Commerce.Errors;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<UserApp> userManager;
        private readonly SignInManager<UserApp> signInManager;
        private readonly IMapper mapper;
        private readonly IAuthService authService;

        public AccountController(UserManager<UserApp> userManager
            ,SignInManager<UserApp> signInManager,
            IMapper mapper,
            IAuthService authService)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mapper = mapper;
            this.authService = authService;
        }

        [ProducesResponseType(typeof(UserDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status401Unauthorized)]
        [HttpPost("LogIn")]
        public async Task<ActionResult<UserDto>> Login(LoginDto logindto) 
        {
            var user= await userManager.FindByEmailAsync(logindto.Email);
            if (user is  null)
            {
               return Unauthorized(new APIResponse(401));
            }
            var res = await signInManager.CheckPasswordSignInAsync(user, logindto.Password, false);
            if (!res.Succeeded) { return Unauthorized(new APIResponse(401)); }

            return Ok(new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await authService.CreateTokenAsync(user, userManager)
            });
        }

        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse), StatusCodes.Status400BadRequest)]
        [HttpPost("Register")]
        public async Task<ActionResult<UserApp>> Register(RegisterDto register)
        {
            var user = new UserApp()
            {
                DisplayName = register.DisplayName,
                Email = register.Email,
                UserName = register.Email.Split("@")[0],
                Gender = register.Gender,
                PhoneNumber = register.PhoneNumber,
            };
            var res = await userManager.CreateAsync(user, register.Password);
            if (!res.Succeeded)
            {
                return BadRequest(new APIResponse(400));
            }
            return Ok(new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await authService.CreateTokenAsync(user, userManager)
            });
        }
        [Authorize]
        [HttpGet("GetInfoCurrentUser")]
        public async Task<ActionResult<UserDto>> GetInfoCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user=await userManager.FindByIdAsync(email);
            return Ok(new UserDto()
            {
               DisplayName= user.DisplayName,
               Email= user.Email,
               Token = await authService.CreateTokenAsync(user, userManager)
            });
        }
        //[Authorize]
        //[HttpPost("SignOut")]
        //public async Task<ActionResult> SignOut()
        //{
        //    await HttpContext.SignOutAsync();
        //    return Ok(new APIResponse(200,"Signed Out Successfully"));
        //}

    }
}
