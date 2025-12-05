using System.ComponentModel.DataAnnotations;

namespace EmployeeDirectory.Models
{
    public class LoginDTO
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
