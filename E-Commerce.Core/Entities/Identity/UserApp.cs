using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Core.Entities.Identity
{
    public class UserApp :IdentityUser
    {
        public string DisplayName { get; set; }
        public string Gender {  get; set; }
        public Address Address { get; set; }

    }
}
