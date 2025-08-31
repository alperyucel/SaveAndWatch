using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaveAndWatch.MVC.CustomAttributes;

namespace SaveAndWatch.MVC.Areas.Admin.Controllers
{
	[Area("Admin")]
	[ActiveUser]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
