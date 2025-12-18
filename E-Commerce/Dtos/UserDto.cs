using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Dtos
{
    public class UserDto
    {
        public string DisplayName { get; set; }

        public string Email { get; set; }
        public string Token { get; set; }
    }
}
