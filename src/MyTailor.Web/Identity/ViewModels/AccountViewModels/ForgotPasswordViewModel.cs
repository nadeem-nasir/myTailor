using System.ComponentModel.DataAnnotations;

namespace MyTailor.Web.ViewModels.AccountViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }
}
