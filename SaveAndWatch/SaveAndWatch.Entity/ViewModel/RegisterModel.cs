using System.ComponentModel.DataAnnotations;

namespace SaveAndWatch.Entity.ViewModel
{
	public class RegisterModel
	{
		[Required(ErrorMessage = "Kullanıcı Adı Girmeniz Gerekmektedir.")]
		public string UserName { get; set; }


		[Required(ErrorMessage = "E-Posta Adresi Girmek Zorunludur.")]
		[DataType(DataType.EmailAddress)]
		public string Email { get; set; }


        [Required(ErrorMessage = "Şifrenizi Girmeniz Gerekmektedir.")]
		[DataType(DataType.Password)]
		public string Password { get; set; }


		[Required(ErrorMessage = "Şifrenizi Yeniden Girmeniz Gerekmektedir.")]
		[DataType(DataType.Password)]
		[Compare("Password",ErrorMessage ="Girilen Şifreler Uyuşmamaktadır.")]
		public string ConfirmPassword { get; set; }
	}
}
