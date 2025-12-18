using E_Commerce.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Service.Contracts
{
    public interface IAuthService
    {
        Task<string> CreateTokenAsync(UserApp user,UserManager<UserApp> userManager);
    }
}
