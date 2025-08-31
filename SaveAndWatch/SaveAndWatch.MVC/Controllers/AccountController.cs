using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SaveAndWatch.Core.Utility;
using SaveAndWatch.Entity.POCO;
using SaveAndWatch.Entity.ViewModel;
using SaveAndWatch.MVC.CustomAttributes;
using SaveAndWatch.MVC.Extensions;
using SaveAndWatch.MVC.Models;
using System.Configuration;

namespace SaveAndWatch.MVC.Controllers
{
	public class AccountController : Controller
	{
		UserManager<AppUser> userManager;
		SignInManager<AppUser> signIn;
		IMapper mapper;
		IConfiguration configuration;
        IHttpClientFactory httpClientFactory;
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signIn, IMapper mapper, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            this.userManager = userManager;
            this.signIn = signIn;
            this.mapper = mapper;
            this.configuration = configuration;
            this.httpClientFactory = httpClientFactory;
        }

        [HttpGet]
		public IActionResult Login()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Login(LoginModel model)
		{
            if (!ModelState.IsValid)
                return View(model);

            //HttpClient client = httpClientFactory.CreateClient();
            //JwtHelper jwtHelper = new JwtHelper(HttpContext, client);
            //jwtHelper.GetToken(model);

            AppUser user = userManager.FindByNameAsync(model.UserName).Result;

            if (!user.EmailConfirmed)
                return View("RegistirationConfirmation");

            var result = signIn.PasswordSignInAsync(model.UserName, model.Password, model.IsRemember, true).Result;

            if (result.Succeeded)
            {
                userManager.ResetAccessFailedCountAsync(user).Wait();
                HttpContext.Session.SetSession("user", model);
                return RedirectToAction("Index", "Home");
            }
            if (result.IsLockedOut)
            {
                return View("ErrorVw", "Hesabınız hatalı giriş denemeleri sonucu kısıtlanmıştır!");
            }

            return View(model);
        }

		[HttpGet]
		public IActionResult Register()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Register(RegisterModel model)
		{

            if (!ModelState.IsValid)
                return View(model);

            var result = userManager.CreateAsync(new AppUser { UserName = model.UserName, Email = model.Email }, model.Password).Result;

            if (result.Succeeded)
            {
                AppUser user = userManager.FindByNameAsync(model.UserName).Result;

                var token = userManager.GenerateEmailConfirmationTokenAsync(user).Result;

                var callBackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, token = token },
                    protocol: HttpContext.Request.Scheme);


                bool a = new EmailService(configuration).SendEmail($"Lütfen E-Posta Adresinizi Doğrulamak için <a href='{callBackUrl}'>buraya tıklayın!</a>", "Confirm Email", true, user.Email);

                userManager.AddToRoleAsync(user, "UserApp").Wait();
              
                if (a)
                    return View("RegistirationConfirmation");
                else
                    return View("Login");
            }
            else
                return View(model);

        }

        public IActionResult ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = userManager.FindByIdAsync(userId).Result;
            if (user == null)
            {
                return RedirectToAction("Index", "Home");

            }

            var result = userManager.ConfirmEmailAsync(user, token).Result;

            if (result.Succeeded)
            {
                return View("ConfirmEmailSuccess");

            }
            return View("ConfirmEmailFailed");
        }

        public IActionResult LogOut()
		{
			signIn.SignOutAsync().Wait();

			return RedirectToAction("Index", "Home");
		}

		[HttpGet]
		[ActiveUser]
		public IActionResult Profile()
		{
			if (User.Identity.IsAuthenticated)
			{
				ProfileModel profile = mapper.Map<ProfileModel>(userManager.FindByNameAsync(User.Identity.Name).Result);
				return View(profile);
			}
			return View();
		}

		[HttpPost]
		public IActionResult ProfileUpdate(ProfileModel model)
		{
			AppUser user = userManager.FindByNameAsync(User.Identity.Name).Result;

			user.Email = model.Email;

			user.PhoneNumber = model.PhoneNumber;
			user.UserName = model.UserName;


			if (!(string.IsNullOrEmpty(model.CurrentPassword) && string.IsNullOrEmpty(model.Password) && string.IsNullOrEmpty(model.ConfirmPassword)))
			{
				var passwordResult = userManager.ChangePasswordAsync(user, model.CurrentPassword, model.Password).Result;
			}

			var userResult = userManager.UpdateAsync(user).Result;

			signIn.RefreshSignInAsync(user).Wait();

			return RedirectToAction("Profile");
		}

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }


        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            AppUser user = userManager.FindByEmailAsync(model.Email).Result;
            if (user == null || !userManager.IsEmailConfirmedAsync(user).Result)
            {
                return View("ForgotPasswordFailed");
            }

            string token = userManager.GeneratePasswordResetTokenAsync(user).Result;

            var callBackUrl = Url.Action("ResetPassword", "Account", new { token = token, email = user.Email }, protocol: HttpContext.Request.Scheme);

            bool result = new EmailService(configuration).SendEmail($"Parola Sıfırlamak için <a href='{callBackUrl}'>buraya tıklayın!</a>", "Reset Password", true, user.Email);

            if (result)
            {
                return View("ForgotPasswordSendEmail");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {

            return View(new ResetPasswordModel { Mail = email, Token = token });
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            AppUser user = userManager.FindByEmailAsync(model.Mail).Result;

            if (user == null)
            {
                return View("ForgotPasswordFailed");
            }

            var result = userManager.ResetPasswordAsync(user, model.Token, model.NewPassword).Result;

            if (result.Succeeded)
            {
                userManager.ResetAccessFailedCountAsync(user).Wait();
                return View("Success", "Parola Değiştirme İşlemi Başarılı");
            }

            return View(model);
        }
    }
}
