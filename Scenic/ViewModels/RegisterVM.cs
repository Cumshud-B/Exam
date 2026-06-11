using System.ComponentModel.DataAnnotations;

namespace Scenic.ViewModels
{
    public class RegisterVM
    {
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; }
        [MinLength(3)]
        [MaxLength(100)]
        public string Surname { get; set; }
        [MinLength(3)]
        [MaxLength(100)]
        public string Username { get; set; }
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
