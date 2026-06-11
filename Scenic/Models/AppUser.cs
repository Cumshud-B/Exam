using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Scenic.Models
{
    public class AppUser : IdentityUser
    {
        [MaxLength(100)]
        [MinLength(1)]
        public string Name { get; set; }
        [MaxLength(100)]
        [MinLength(1)]
        public string Surname { get; set; }
        [MaxLength(100)]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [MinLength(8)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [MinLength(8)]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
