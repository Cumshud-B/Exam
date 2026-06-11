using System.ComponentModel.DataAnnotations;

namespace Scenic.ViewModels
{
    public class LoginVM
    {
        [MaxLength(100)]
        [MinLength(3)]
        public string UsernameOrEmail { get; set; }
        [MinLength(8)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool IsPersistent { get; set; }
    }
}
