using System.ComponentModel.DataAnnotations;

namespace FinancialPlatform.Web.Models.User
{
    public class LoginUserDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}