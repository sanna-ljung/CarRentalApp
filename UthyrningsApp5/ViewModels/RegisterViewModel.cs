using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace UthyrningsApp5.ViewModels
{
    [Authorize(Policy = "CustomerOnly")]

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Förnamn krävs")]
        [StringLength(100, ErrorMessage = "Namnet kan inte vara längre än 100 tecken")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Efternamn krävs")]
        [StringLength(100, ErrorMessage = "Namnet kan inte vara längre än 100 tecken")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "E-post krävs")]
        [EmailAddress(ErrorMessage = "Ogiltig e-postadress")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Lösenord krävs")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
