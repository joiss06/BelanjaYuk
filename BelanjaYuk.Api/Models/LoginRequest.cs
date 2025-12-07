using System.ComponentModel.DataAnnotations;

namespace BelanjaYuk.Api.Models
{
    public class LoginRequest
    {
        [Required]
        public string EmailOrPhone { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}