using System.ComponentModel.DataAnnotations;

namespace UthyrningsApp5.ViewModels
{
    public class AdminLoginViewModel
    {
        [Required(ErrorMessage = "E-post krävs")]
        [EmailAddress(ErrorMessage = "Ogiltig e-postadress")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Lösenord krävs")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }
}
