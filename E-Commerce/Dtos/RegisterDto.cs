using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Dtos
{
    public class RegisterDto
    {
        [Required]
        public string DisplayName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Gender {  get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }
    }
}
