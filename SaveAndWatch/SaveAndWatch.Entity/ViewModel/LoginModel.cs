using System.ComponentModel.DataAnnotations;

namespace SaveAndWatch.Entity.ViewModel
{
	public class LoginModel
	{
        [Required(ErrorMessage ="Kullanıcı Adı Girmeniz Gerekmektedir.")]
        public string UserName { get; set; }

        [Required(ErrorMessage ="Şifrenizi Girmeniz Gerekmektedir.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool IsRemember { get; set; }
    }
}
