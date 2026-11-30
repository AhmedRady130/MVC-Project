using System.ComponentModel.DataAnnotations;

namespace Demo.Presention.ViewModel
{
    public class ForgetPasswordViewModel
    {
        [DataType(DataType.EmailAddress)]
        public String Email { get; set; } = null!;
    }
}
