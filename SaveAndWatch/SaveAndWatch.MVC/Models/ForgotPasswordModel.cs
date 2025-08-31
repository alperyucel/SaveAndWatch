using System.ComponentModel.DataAnnotations;

namespace SaveAndWatch.MVC.Models
{
    public class ForgotPasswordModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
