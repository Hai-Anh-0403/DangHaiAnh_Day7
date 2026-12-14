using System.ComponentModel.DataAnnotations;

namespace Day6_DuongVietNam2.Models
{
    public class LoginViewModel
    {
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
