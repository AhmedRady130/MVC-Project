using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Demo.Presention.ViewModel
{
    public class RegisterViewModel
    {
        [MaxLength(50)]
        [Required(ErrorMessage ="First can't be null ")]
        public string FirstName { get; set; }
        [MaxLength(50)]
        [Required(ErrorMessage = "Last can't be null")]
        public string LastName { get; set; }
        [MaxLength(50)]
        [Required]
        public string UserName { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
        public bool IsAgree { get; set; }
    }
}
